using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Helpers;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using static Petronas.Core.Common.Constant;
using Attachment = System.Net.Mail.Attachment;

namespace Petronas.EmailSenderService
{
    public class EmailHelper : IDisposable
    {
        #region Constructors

        public EmailHelper()
        {
            var smtpServer = CommonHelper.GetAppSetting(Constant.EmailConfiguration.SmtpServer);
            var smtpPort = CommonHelper.GetAppSettingIntValue(Constant.EmailConfiguration.SmtpPort);
            var enableSsl = CommonHelper.GetAppSettingBooleanValue(Constant.EmailConfiguration.SmtpEnableSsl);
            var smtpUsername = CommonHelper.GetAppSetting(Constant.EmailConfiguration.SmtpUsername);
            var smtpPassword = CommonHelper.GetAppSetting(Constant.EmailConfiguration.SmtpPassword);

            _client = new SmtpClient(smtpServer, smtpPort)
            {
                EnableSsl = enableSsl,
                UseDefaultCredentials = false
            };
            if (!string.IsNullOrWhiteSpace(smtpUsername))
            {
                _client.Credentials = new NetworkCredential(
                    smtpUsername, smtpPassword,
                    string.IsNullOrWhiteSpace(smtpServer) ? null : smtpServer);
            }

            LoggerHelper.WriteLog("****** SmtpClient:" +
                                  $"{Environment.NewLine}   - Server: {_client.Host}" +
                                  $"{Environment.NewLine}   - Port: {_client.Port}" +
                                  $"{Environment.NewLine}   - UserName: {smtpUsername}" +
                                  $"{Environment.NewLine}   - Password: {smtpPassword}" +
                                  $"{Environment.NewLine}   - SSL: {_client.EnableSsl}");
        }

        #endregion

        #region Properties

        private readonly SmtpClient _client;
        private bool _disposed = false;

        private IPetronasUnitOfWork _unitOfWork;

        public IPetronasUnitOfWork UnitOfWork
        {
            get
            {
                if (_unitOfWork == null)
                    _unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(),
                        new UserIdentityForBackgroundJob());
                return _unitOfWork;
            }
        }

        /// <summary>
        ///     Storage unit of work.
        /// </summary>
        private IStorageUnitOfWork _storageUnitOfWork;

        /// <summary>
        ///     Get storage unit of work.
        /// </summary>
        public IStorageUnitOfWork StorageUnitOfWork =>
            _storageUnitOfWork ?? (_storageUnitOfWork = new StorageUnitOfWork(new StorageDbContext()));


        #endregion

        #region Methods

        public void SendEmails()
        {
            LoggerHelper.WriteLog("Retrieve emails from email queue.");
            var unSendEmails = GetUnSendEmail();
            LoggerHelper.WriteLog("Unsent emails count: " + unSendEmails.ToList().Count);
            if (!unSendEmails.Any()) return;

            //get appSetting
            string smtpEmailSender = CommonHelper.GetAppSetting(Constant.EmailConfiguration.SmtpEmailSender);
            var stopEmailBatchExceptionMessage = CommonHelper.GetAppSetting(Constant.EmailConfiguration.StopEmailBatchExceptionMessage);
            var lstStopEmailBatchExceptionMessage = new List<string>();
            if (!string.IsNullOrEmpty(stopEmailBatchExceptionMessage))
            {
                lstStopEmailBatchExceptionMessage = stopEmailBatchExceptionMessage
                    .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(m => m.Trim())
                    .ToList();
            }

            var listRetryDelayTimeInMinute = new List<int>();
            var retryDelayTimeInMinuteText = CommonHelper.GetAppSetting(Constant.EmailConfiguration.RetryDelayTimeInMinute);
            if (!string.IsNullOrEmpty(retryDelayTimeInMinuteText))
            {
                listRetryDelayTimeInMinute = retryDelayTimeInMinuteText
                    .Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(m => m.Trim().ForceToInt())
                    .ToList();
            }

            //send emails
            foreach (var email in unSendEmails)
            {
                LoggerHelper.WriteLog("=============== Email Info ===============");
                LoggerHelper.WriteLog("Sender Email: " + smtpEmailSender);
                LoggerHelper.WriteLog("Receiver Emails: " + email.ReceiverEmails);
                LoggerHelper.WriteLog("Cc Emails: " + email.CCEmails);
                LoggerHelper.WriteLog("Bcc Emails: " + email.BCCEmails);
                LoggerHelper.WriteLog("Email Title: " + email.EmailTitle);
                //LoggerHelper.WriteLog("Email Content: " + email.EmailContent);
                LoggerHelper.WriteLog("=============== End Email Info ===============");

                try
                {
                    var mail = new MailMessage
                    {
                        From = new MailAddress(smtpEmailSender),
                        Subject = email.EmailTitle.Replace('\r', ' ').Replace('\n', ' '),
                        Body = email.EmailContent,
                        BodyEncoding = Encoding.UTF8,
                        IsBodyHtml = true
                    };

                    foreach (var address in GetListValidEmailAddress(email.ReceiverEmails)) mail.To.Add(address);
                    foreach (var address in GetListValidEmailAddress(email.CCEmails)) mail.CC.Add(address);
                    foreach (var address in GetListValidEmailAddress(email.BCCEmails)) mail.Bcc.Add(address);

                    AddAttachmentsToEmail(mail, email.Attachments);

                    LoggerHelper.WriteLog("----------- Sending email started----------------");
                    _client.Send(mail);
                    LoggerHelper.WriteLog("----------- Updating email status started-----------------");
                    UpdateStatusEmail(email, true);
                    LoggerHelper.WriteLog("----------- Sending email completed-----------------");
                }
                catch (SmtpFailedRecipientsException ex)
                {
                    LoggerHelper.WriteLogRecipientFail("Email Recipient failed: ", ex.FailedRecipient);
                    UpdateStatusEmail(email, true);
                }
                catch (Exception ex)
                {
                    LoggerHelper.WriteLog("Sending email failed.", ex);
                    UpdateStatusEmail(email, false, listRetryDelayTimeInMinute);

                    if (!lstStopEmailBatchExceptionMessage.Any()) continue;
                    if (lstStopEmailBatchExceptionMessage.Any(m => ex.ToString().Contains(m)))
                    {
                        //stop sending email, will run next minute
                        LoggerHelper.WriteLog("Email service stopped and will run next minute.");
                        return;
                    }
                }
            }
        }

        private List<string> GetListValidEmailAddress(string emails)
        {
            var result = new List<string>();
            if (string.IsNullOrWhiteSpace(emails)) return result;

            foreach (var address in emails.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                if (IsEmailValid(address))
                    result.Add(address);

            return result;
        }

        private bool IsEmailValid(string emailAddress)
        {
            try
            {
                new MailAddress(emailAddress);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private void AddAttachmentsToEmail(MailMessage mail, string attachmentIds)
        {
            if (string.IsNullOrEmpty(attachmentIds)) return;

            var attachments = GetAttachments(attachmentIds);
            foreach (var attachment in attachments)
            {
                var contentFile = attachment.ContentFile ??
                                  BlobStorageHelper.GetItemFromAzureStorage(attachment.ReferenceId, attachment.Id);
                if (contentFile != null)
                {
                    mail.Attachments.Add(new Attachment(new MemoryStream(contentFile),
                        attachment.FileName + attachment.Extension));
                }
            }
        }

        private IList<StorageAttachment> GetAttachments(string attachments)
        {
            try
            {
                var attachmentIds = attachments.Split(';').Select(a => new Guid(a)).ToList();

                if (!attachmentIds.Any())
                    return new List<StorageAttachment>();

                return StorageUnitOfWork.AttachmentRepository.GetQuery(m => attachmentIds.Contains(m.Id))
                    .ToList();
            }
            catch
            {
                return new List<StorageAttachment>();
            }
        }

        private void UpdateStatusEmail(EmailQueue email, bool isSuccess, List<int> listRetryDelayTimeInMinute = null)
        {
            if (!isSuccess)
            {
                email.TrialCount++;

                if (listRetryDelayTimeInMinute != null)
                {
                    //get next retry delay in minutes from app config. If over, using last one
                    var nextRetryDelayTimeInMinute = email.TrialCount <= listRetryDelayTimeInMinute.Count
                        ? listRetryDelayTimeInMinute[email.TrialCount - 1]
                        : listRetryDelayTimeInMinute.Last();

                    email.NextRetryAt = DateTime.Now.AddMinutes(nextRetryDelayTimeInMinute);
                }
                else
                {
                    email.NextRetryAt = null;
                }

                UnitOfWork.EmailQueueRepository.Update(email);
            }
            else
            {
                var now = DateTime.Now;

                email.SentAt = now;
                UnitOfWork.EmailQueueRepository.Delete(email);

                var emailSentItem = new EmailSent
                {
                    EmailId = email.Id,
                    SendDateTime = now
                };
                UnitOfWork.EmailSentRepository.Add(emailSentItem);
            }

            UnitOfWork.SaveChanges();
        }

        private List<EmailQueue> GetUnSendEmail()
        {
            var limitSendOneTime = CommonHelper.GetAppSettingIntValue(Constant.EmailConfiguration.LimitSendOneTime);
            var maxRetryTimes = CommonHelper.GetAppSettingIntValue(Constant.EmailConfiguration.MaxRetryTimes);
            var now = DateTime.Now;

            return UnitOfWork.EmailQueueRepository
                .GetQuery(m => m.TrialCount <= maxRetryTimes
                               && (m.TrialCount == 0
                                   || (m.TrialCount > 0
                                       && m.NextRetryAt != null
                                       && m.NextRetryAt <= now
                                   ))
                               && (!string.IsNullOrEmpty(m.ReceiverEmails)
                                   || !string.IsNullOrEmpty(m.CCEmails)
                                   || !string.IsNullOrEmpty(m.BCCEmails)))
                .OrderBy(e => e.UpdatedAt)
                .Take(limitSendOneTime)
                .ToList();
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            // Dispose unmanaged resources.
            // set large fields to null.
            _unitOfWork = null;
            _storageUnitOfWork = null;
            _client.Dispose();
            _disposed = true;

            GC.SuppressFinalize(this);
        }

        #endregion
    }
}