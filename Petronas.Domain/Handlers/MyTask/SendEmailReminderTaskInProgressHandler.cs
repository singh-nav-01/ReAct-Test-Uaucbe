using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MyTask;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MyTask
{
    public class SendEmailReminderTaskInProgressHandler : BaseHandler, ICommandHandler<SendEmailReminderTaskInProgressCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IStorageUnitOfWork _storageUnitOfWork;

        private readonly List<string> LstUaucReportStatus = new List<string>()
        {
            Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingEndorsement,
            Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingForApproval,
            Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Reverted,
        };

        private readonly List<string> LstActionItemStatus = new List<string>()
        {
            Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionSubmitted,
            Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.PendingCancelledApproval,
            Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.PendingReassignActionPartyApproval,
            Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.PendingRevisedDueDateApproval,
            Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionPendingVerification,
        };

        public SendEmailReminderTaskInProgressHandler(IApplicationSignInManager signInManager, IPetronasUnitOfWork unitOfWork, IStorageUnitOfWork storageUnitOfWork) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _storageUnitOfWork = storageUnitOfWork;
        }

        public async Task<bool> ExecuteAsync(SendEmailReminderTaskInProgressCommand request)
        {
            if (request.IsRecorsActionItem)
                SendEmailActionItem(request);
            else
                SendEmailUaucReport(request);

            await unitOfWork.SaveChangesAsync();

            return true;
        }

        private void SendEmailActionItem(SendEmailReminderTaskInProgressCommand request)
        {
            var contents = new StringBuilder();

            string domainUrl = ConfigurationManager.AppSettings["ClientURL"];

            var actionItem = unitOfWork.ActionItemRepository.GetById(request.Id);

            if (actionItem != null && LstActionItemStatus.Contains(actionItem.Status) && request.FindingId.HasValue)
            {
                var uauc = unitOfWork.UAUCReportRepository.GetQuery()
                    .Where(x => x.Id == actionItem.UAUCReportId)
                    .Select(x => new
                    {
                        x.StopWork,
                        Level = x.Level != null ? x.Level.Name : null
                    })
                    .FirstOrDefault();

                var filter = new FilterDataModel
                {
                    EnterpriseId = actionItem.MDEnterpriseId,
                    IsStopWork = uauc?.StopWork,
                    StopWorkLevel = uauc?.Level
                };

                var inforAction = GetActionRoleName(request, filter);

                var fullUrl = domainUrl + request.Url.Replace("//", "");

                var finding = unitOfWork.FindingRepository.GetById(request.FindingId.Value);

                contents.Append($"<p>Dear UAUC {inforAction.RoleName},<br/><br/>");
                contents.Append($"This is a reminder from {_signInManager.CurrentUser.DisplayName} <br /><br />");

                switch (request.Status)
                {
                    case Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionSubmitted:
                        {
                            contents.Append($"Action Item Reference No. <a href='{fullUrl}'>{request.Ref}</a> has been submitted." +
                                            $" Please refer to the HSE detail status table below for your action:<br />&nbsp;</p>");
                            break;
                        }
                    case Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.PendingCancelledApproval:
                        {
                            contents.Append($"Action Item Reference No. <a href='{fullUrl}'>{request.Ref}</a> has been cancelled." +
                                            $" Please refer to the HSE detail status table below for your action:<br />&nbsp;</p>");
                            break;
                        }
                    case Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.PendingRevisedDueDateApproval:
                        {
                            contents.Append($"Action Item Reference No. <a href='{fullUrl}'>{request.Ref}</a> has been requested for revised due date." +
                                            $" Please refer to the HSE detail status table below for your action:<br />&nbsp;</p>");
                            break;
                        }
                    case Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.PendingReassignActionPartyApproval:
                        {
                            contents.Append($"Action Item Reference No. <a href='{fullUrl}'>{request.Ref}</a> has been requested for re-assign action party." +
                                            $" Please refer to the HSE detail status table below for your action:<br />&nbsp;</p>");
                            break;
                        }
                    case Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionPendingVerification:
                        {
                            contents.Append($"Action Item Reference No. <a href='{fullUrl}'>{request.Ref}</a> has been completed." +
                                            $" Please refer to the HSE detail status table below for your action:<br />&nbsp;</p>");
                            break;
                        }
                }

                var locationName = unitOfWork.MDLocationRepository.GetQuery(true)
                                    .FirstOrDefault(c => c.Id == finding.UAUCReport.LocationId)?.Name;

                var attachments = _storageUnitOfWork.AttachmentRepository.GetQuery(t => t.ReferenceId == finding.UAUCReportId)
                                  .Select(t => new
                                  {
                                      Name = t.FileName,
                                      t.Id
                                  }).ToList();

                var attachmentHtml = string.Empty;
                attachments.ForEach(t => attachmentHtml += $"<a target='_blank' href='{CommonHelper.GetServerApiUrl()}/api/v1/attachment/download/{t.Id}'>{t.Name}</a><br />");

                contents.Append("<table>" +
                                    "<tbody>" +
                                        "<tr>" +
                                            "<th style='background-color:#d9d9d9; text-align:center'>Ref No</th>" +
                                            "<th style='background-color:#d9d9d9; text-align:center'>Task</th>" +
                                            "<th style='background-color:#d9d9d9; text-align:center'>Action By</th>" +
                                            "<th style='background-color:#d9d9d9; text-align:center'>Action Date &amp; Time</th>" +
                                            "<th style='background-color:#d9d9d9; text-align:center'>Status</th>" +
                                            "<th style='background-color:#d9d9d9; text-align:center'>Action Description</th>" +
                                            "<th style='background-color:#d9d9d9; text-align:center'>Action Item Due Date</th>" +
                                        "</tr>");
                contents.Append("<tr>" +
                                    $"<th style='background-color:#d9d9d9; text-align:center'>{request.Ref}</th>" +
                                    $"<th style='background-color:#d9d9d9; text-align:center'>{request.RequiredAction}</th>" +
                                    $"<th style='background-color:#d9d9d9; text-align:center'>{actionItem.UpdatedBy.DisplayName}</th>" +
                                    $"<th style='background-color:#d9d9d9; text-align:center'>{request.UpdatedAt}</th>" +
                                    $"<th style='background-color:#d9d9d9; text-align:center'>{request.Status}</th>" +
                                    $"<th style='background-color:#d9d9d9; text-align:center'>{request.Title}</th>" +
                                    $"<th style='background-color:#d9d9d9; text-align:center'>{request.DueDateDisplay}</th>" +
                                "</tr>");
                contents.Append("</tbody>" +
                                "</table>");
                contents.Append("Below is the Finding details for your refernce:");
                contents.Append("<table>" +
                                   "<tbody>" +
                                       "<tr>" +
                                           "<th style='background-color:#d9d9d9; text-align:center'>Finding</th>" +
                                           "<th style='background-color:#d9d9d9; text-align:center'>Location</th>" +
                                           "<th style='background-color:#d9d9d9; text-align:center'>Exact Location</th>" +
                                           "<th style='background-color:#d9d9d9; text-align:center'>Attachment</th>" +
                                       "</tr>");
                contents.Append($"<tr>" +
                                    $"<th style='background-color:#d9d9d9; text-align:center'>{finding.FindingDetails}</th>" +
                                    $"<th style='background-color:#d9d9d9; text-align:center'>{locationName}</th>" +
                                    $"<th style='background-color:#d9d9d9; text-align:center'>{finding.UAUCReport.ExactLocation}</th>" +
                                    $"<th style='background-color:#d9d9d9; text-align:center'>{attachmentHtml}</th>" +
                                $"</tr>");
                contents.Append("</tbody>" +
                                "</table>");

                contents.Append("<br/><p>This is computer-generated notification, signature is not required.</p>" +
                                "<img src='https://hsseuauc.petronas.com/api/content/images/footer-email.png'>");


                unitOfWork.EmailQueueRepository.Add(new EmailQueue
                {
                    ReceiverEmails = string.Join(";", inforAction.ReceiverEmails),
                    CCEmails = string.Join(";", inforAction.CCEmails),
                    EmailTitle = $"UAUC_Action Item: {request.Ref} Reminder! {request.Remark}",
                    EmailContent = contents.ToString(),
                    IsBodyHtml = true,
                    TrialCount = 0,
                    IsDeleted = false,
                });

                actionItem.CountSendEmail++;
                actionItem.SubmitDateSendEmail = DateTime.Now;
                unitOfWork.ActionItemRepository.Update(actionItem);
            }

        }

        private void SendEmailUaucReport(SendEmailReminderTaskInProgressCommand request)
        {
            var contents = new StringBuilder();

            string domainUrl = ConfigurationManager.AppSettings["ClientURL"];

            var uaucReport = unitOfWork.UAUCReportRepository.GetById(request.Id);

            if (uaucReport != null && LstUaucReportStatus.Contains(uaucReport.Status))
            {
                var filter = new FilterDataModel();

                var inforAction = GetActionRoleName(request, filter);

                var fullUrl = domainUrl + request.Url.Replace("//", "");

                contents.Append($"<p>Dear {inforAction.RoleName},<br/><br/>");
                contents.Append($"This is a reminder from {_signInManager.CurrentUser.DisplayName} <br /><br />");

                if (uaucReport.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Reverted)
                {
                    contents.Append($"UAUC Report No. <a href='{fullUrl}'>{request.Ref}</a> has been reverted." +
                     $" Please refer to the Report detail status table below for your action:<br />&nbsp;</p>");

                    var remarks = unitOfWork.WorkflowHistoryRepository.GetQuery(x => x.RecordId == request.Id && x.ToState == uaucReport.Status)
                                    .FirstOrDefault()?.Remark;

                    contents.Append("<table>" +
                               "<tbody>" +
                                   "<tr>" +
                                       "<th style='background-color:#d9d9d9; text-align:center'>No</th>" +
                                       "<th style='background-color:#d9d9d9; text-align:center'>Task</th>" +
                                       "<th style='background-color:#d9d9d9; text-align:center'>Action By</th>" +
                                       "<th style='background-color:#d9d9d9; text-align:center'>Action Date &amp; Time</th>" +
                                       "<th style='background-color:#d9d9d9; text-align:center'>Remarks</th>" +
                                       "<th style='background-color:#d9d9d9; text-align:center'>Status</th>" +
                                   "</tr>");
                    contents.Append($"<tr>" +
                                        $"<th style='background-color:#d9d9d9; text-align:center'>{request.Ref}</th>" +
                                        $"<th style='background-color:#d9d9d9; text-align:center'>{request.RequiredAction}</th>" +
                                        $"<th style='background-color:#d9d9d9; text-align:center'>{uaucReport.UpdatedBy.DisplayName}</th>" +
                                        $"<th style='background-color:#d9d9d9; text-align:center'>{request.UpdatedAt}</th>" +
                                        $"<th style='background-color:#d9d9d9; text-align:center'>{remarks}</th>" +
                                        $"<th style='background-color:#d9d9d9; text-align:center'>{request.Status}</th>" +
                                    $"</tr>");
                    contents.Append("</tbody>" +
                                    "</table>");
                }
                else
                {
                    contents.Append($"UAUC Report No. <a href='{fullUrl}'>{request.Ref}</a> has been submitted." +
                     $" Please refer to the Report detail status table below for your action:<br />&nbsp;</p>");

                    contents.Append("<table>" +
                               "<tbody>" +
                                   "<tr>" +
                                       "<th style='background-color:#d9d9d9; text-align:center'>No</th>" +
                                       "<th style='background-color:#d9d9d9; text-align:center'>Task</th>" +
                                       "<th style='background-color:#d9d9d9; text-align:center'>Action By</th>" +
                                       "<th style='background-color:#d9d9d9; text-align:center'>Action Date &amp; Time</th>" +
                                       "<th style='background-color:#d9d9d9; text-align:center'>Status</th>" +
                                   "</tr>");
                    contents.Append($"<tr>" +
                                        $"<th style='background-color:#d9d9d9; text-align:center'>{request.Ref}</th>" +
                                        $"<th style='background-color:#d9d9d9; text-align:center'>{request.RequiredAction}</th>" +
                                        $"<th style='background-color:#d9d9d9; text-align:center'>{uaucReport.UpdatedBy.DisplayName}</th>" +
                                        $"<th style='background-color:#d9d9d9; text-align:center'>{request.UpdatedAt}</th>" +
                                        $"<th style='background-color:#d9d9d9; text-align:center'>{request.Status}</th>" +
                                    $"</tr>");
                    contents.Append("</tbody>" +
                                    "</table>");
                }

                contents.Append("<br/>" +
                                "<p>Please click on the UAUC Report No link above to view the Report record detail.</p>" +
                                "<p>This is computer-generated notification, signature is not required.</p><br/>" +
                                "<img src='https://hsseuauc.petronas.com/api/content/images/footer-email.png'>");

                unitOfWork.EmailQueueRepository.Add(new EmailQueue
                {
                    ReceiverEmails = string.Join(";", inforAction.ReceiverEmails),
                    CCEmails = string.Join(";", inforAction.CCEmails),
                    EmailTitle = $"UAUC_Report: {request.Ref} Reminder! {request.Remark}",
                    EmailContent = contents.ToString(),
                    IsBodyHtml = true,
                    TrialCount = 0,
                    IsDeleted = false,
                });

                uaucReport.CountSendEmail++;
                uaucReport.SubmitDateSendEmail = DateTime.Now;
                unitOfWork.UAUCReportRepository.Update(uaucReport);
            }
        }

        private InformationAction GetActionRoleName(SendEmailReminderTaskInProgressCommand request, FilterDataModel filter)
        {
            var result = new InformationAction();

            switch (request.Status)
            {
                case Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingEndorsement:
                    {
                        result.RoleName = "UAUC Endorser";

                        var emails = unitOfWork.UserRepository.GetQuery(x => x.Id == request.EndorserId)
                                        .FirstOrDefault()?.Email;

                        result.ReceiverEmails.Add(emails);

                        var otherEndorserIds = unitOfWork.UAUCReportOtherEndorserRepository
                                                   .GetQuery(x => x.UAUCReportId == request.Id)
                                                   .Select(x => x.UserId)
                                                   .ToList();

                        GetLstToEmails(result, otherEndorserIds);

                        break;
                    }
                case Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingForApproval:
                    {
                        result.RoleName = "UAUC Resumption Authority";

                        var emails = unitOfWork.UserRepository.GetQuery(x => x.Id == request.ResumptionAuthorityId)
                                       .FirstOrDefault()?.Email;

                        result.ReceiverEmails.Add(emails);

                        var otherEndorserIds = unitOfWork.UAUCReportOtherResumptionAuthorityRepository
                                                  .GetQuery(x => x.UAUCReportId == request.Id)
                                                  .Select(x => x.UserId)
                                                  .ToList();

                        GetLstToEmails(result, otherEndorserIds);

                        break;
                    }
                case Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Reverted:
                    {
                        result.RoleName = "UAUC Reporter";

                        var emails = unitOfWork.UserRepository.GetQuery(x => x.Id == request.ReporterId)
                                      .FirstOrDefault()?.Email;

                        result.ReceiverEmails.Add(emails);

                        var otherObservers = unitOfWork.UAUCReportOtherObserverRepository
                                                .GetQuery(x => x.UAUCReportId == request.Id && x.IsRegisterUser)
                                                .Select(x => x.UserId.Value)
                                                .ToList();

                        GetLstToEmails(result, otherObservers);

                        break;
                    }
                case Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionSubmitted:
                    {
                        result.RoleName = "Action Party";

                        var emails = unitOfWork.UserRepository.GetQuery(x => x.Id == request.ActionPartyId)
                                     .FirstOrDefault()?.Email;

                        result.ReceiverEmails.Add(emails);

                        var lstToEmail = new List<Guid>();
                        GetCCWithOtherActionParty(request.Id, lstToEmail);

                        GetLstToEmails(result, lstToEmail);

                        break;
                    }
                case Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.PendingCancelledApproval:
                    {
                        result.RoleName = "Due Date Extension Approver";

                        var emails = unitOfWork.UserRepository.GetQuery(x => x.Id == request.ActionPartyId)
                                    .FirstOrDefault()?.Email;

                        result.ReceiverEmails.Add(emails);

                        var lstToEmail = new List<Guid>();
                        GetCCWithOtherActionParty(request.Id, lstToEmail);

                        GetLstToEmails(result, lstToEmail);

                        break;
                    }
                case Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.PendingRevisedDueDateApproval:
                    {
                        result.RoleName = "Due Date Extension Approver";

                        Nullable<Guid> userReceiverId = null;
                        if (filter.IsStopWork == true)
                        {
                            if (filter.StopWorkLevel == Constant.Level.LevelOne)
                                userReceiverId = request.EndorserId;
                            else
                                userReceiverId = request.ResumptionAuthorityId;
                        }
                        else
                            userReceiverId = request.EndorserId;

                        var emails = unitOfWork.UserRepository.GetQuery(x => x.Id == userReceiverId)
                                   .FirstOrDefault()?.Email;

                        result.ReceiverEmails.Add(emails);

                        GetOtherEndorseActionItem(request, result);

                        break;
                    }
                case Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.PendingReassignActionPartyApproval:
                    {
                        result.RoleName = "Reassignment Approver";

                        Nullable<Guid> userReceiverId = null;

                        if (filter.IsStopWork == true)
                        {
                            if (filter.StopWorkLevel == Constant.Level.LevelOne)
                                userReceiverId = request.EndorserId;
                            else
                                userReceiverId = request.ResumptionAuthorityId;
                        }
                        else
                            userReceiverId = request.EndorserId;

                        var emails = unitOfWork.UserRepository.GetQuery(x => x.Id == userReceiverId)
                                    .FirstOrDefault()?.Email;

                        result.ReceiverEmails.Add(emails);

                        GetOtherEndorseActionItem(request, result);

                        break;
                    }
                case Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionPendingVerification:
                    {
                        result.RoleName = "Action Verifier";

                        var emails = unitOfWork.UserRepository.GetQuery(x => x.Id == request.ActionVerifierId)
                                    .FirstOrDefault()?.Email;

                        result.ReceiverEmails.Add(emails);

                        var lstToEmail = new List<Guid>();
                        GetCCWithOtherActionVerifier(request.Id, lstToEmail);

                        GetLstToEmails(result, lstToEmail);

                        break;
                    }
            }

            return result;
        }

        private void GetOtherEndorseActionItem(SendEmailReminderTaskInProgressCommand request, InformationAction result)
        {
            var lstToEmail = new List<Guid>();
            var finding = unitOfWork.FindingRepository.GetById(request.FindingId.Value);
            if (finding != null)
            {
                var uaucReport = unitOfWork.UAUCReportRepository
                                    .GetQuery()
                                    .FirstOrDefault(c => c.Id == finding.UAUCReportId);

                if (uaucReport != null && uaucReport.ResumptionAuthorityId.HasValue)
                {
                    lstToEmail.Add(uaucReport.ResumptionAuthorityId.Value);
                }

                var otherResumptionAuthorities = unitOfWork.UAUCReportOtherResumptionAuthorityRepository
                                                    .GetQuery(x => x.UAUCReportId == finding.UAUCReportId)
                                                    .Select(x => x.UserId)
                                                    .ToList();
                if (otherResumptionAuthorities.Any())
                {
                    lstToEmail.AddRange(otherResumptionAuthorities);
                }

                GetLstToEmails(result, lstToEmail);
            }
        }

        private void GetLstCcEmails(InformationAction result, List<Guid> lstCcEmail)
        {
            if (lstCcEmail.Any())
            {
                var ccEmails = unitOfWork.UserRepository.GetQuery(x => lstCcEmail.Contains(x.Id))
                                    .Select(x => x.Email)
                                    .ToList();

                result.CCEmails.AddRange(ccEmails);
            }
        }

        private void GetLstToEmails(InformationAction result, List<Guid> lstToEmail)
        {
            if (lstToEmail.Any())
            {
                var toEmails = unitOfWork.UserRepository.GetQuery(x => lstToEmail.Contains(x.Id))
                                    .Select(x => x.Email)
                                    .ToList();

                result.ReceiverEmails.AddRange(toEmails);
            }
        }

        private void GetCCWithOtherActionParty(Guid actionItemId, List<Guid> lstEmail)
        {
            var otherActionParties = unitOfWork.ActionItemOtherActionPartyRepository
                                                                .GetQuery(x => x.ActionItemId == actionItemId)
                                                                .Select(x => x.UserId)
                                                                .ToList();

            if (otherActionParties.Any())
                lstEmail.AddRange(otherActionParties);
        }

        private void GetCCWithOtherActionVerifier(Guid actionItemId, List<Guid> lstEmail)
        {
            var userIds = unitOfWork.ActionVerifierRepository
                                                                .GetQuery(x => x.ActionItemId == actionItemId && x.UserId.HasValue)
                                                                .Select(x => x.UserId.Value)
                                                                .ToList();

            if (userIds.Any())
                lstEmail.AddRange(userIds);
        }

        private void GetCCWithRoleSystemAdmin(Guid? enterpriseId, List<Guid> lstCcEmail)
        {
            enterpriseId = enterpriseId ?? _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var role = unitOfWork.RoleRepository
                       .GetQuery()
                       .Where(m => m.Name == Constant.UserRole.SystemAdministrator)
                       .FirstOrDefault();

            var userRoleIds = role.Users.Select(c => c.UserId).ToList();

            var userAdminIds = unitOfWork.MDEnterpriseUserMappingRepository.GetQuery()
                            .Where(c => userRoleIds.Contains(c.UserId) && c.MDEnterpriseId == enterpriseId)
                            .Select(c => c.UserId)
                            .ToList();

            if (userAdminIds.Any())
                lstCcEmail.AddRange(userAdminIds);
        }
    }

    public class InformationAction
    {
        public string RoleName { get; set; }
        public List<string> ReceiverEmails { get; set; } = new List<string>();
        public List<string> CCEmails { get; set; } = new List<string>();
    }

    public class FilterDataModel
    {
        public Guid? EnterpriseId { get; set; }
        public bool? IsStopWork { get; set; }
        public string StopWorkLevel { get; set; }
    }
}
