using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.Services;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.UAUC;
using Petronas.Model.Entities;
using System;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Services
{
    public class EmailServiceForEndorserHandler : BaseHandler, ICommandHandler<EmailServiceForEndorserCommand, bool>
    {
        #region
        private readonly IApplicationSignInManager _signInManager;
        #endregion

        #region Constructors

        public EmailServiceForEndorserHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        #endregion

        #region Method

        public async Task<bool> ExecuteAsync(EmailServiceForEndorserCommand request)
        {
            var startDate = new DateTime(2022, 1, 1);
            var totalDays = (int)(DateTime.Now - startDate).TotalDays;
            if (totalDays % 2 != 0)
            {
                return false;
            }

            string url = ConfigurationManager.AppSettings["ClientURL"] + "/web/uauc-report/details/";
            string emailSubject = "UAUC Report Submission Notification";
            string EmailBodyTemplate =
                @"<p>Dear Person In Charge,<br /><br />UAUC reports have been submitted. Please refer to the Report detail status table below for your action: <br /><br /></p>
<table style='border-collapse: collapse; border: 1px solid black;'>
<tbody>
<tr>
<th style = 'border: 1px solid black; background-color: #d9d9d9; text-align: center;'> No </th>
<th style='border: 1px solid black; background-color: #d9d9d9; text-align: center;'>Action By</th>
<th style = 'border: 1px solid black; background-color: #d9d9d9; text-align: center;'> Action Date &amp; Time</th>
<th style = 'border: 1px solid black; background-color: #d9d9d9; text-align: center;'> Endorser</th>
</tr>
{0}
</tbody>
</table>
<p><br /><br /> Please click on the UAUC Report No.link above to view the Report record detail.<br /><br /> This is computer generated notification, signature is not required.</p>";

            string RowTemplate = @"<tr>
            <td style='border: 1px solid black; text-align: center; padding: 3px 10px 3px 10px;'><a href='{0}'>{1}</a></td>
            <td style = 'border: 1px solid black; text-align: center; padding: 3px 10px 3px 10px;'> {2} </td>
            <td style='border: 1px solid black; text-align: center; padding: 3px 10px 3px 10px;'>{3}</td>
            <td style='border: 1px solid black; text-align: center; padding: 3px 10px 3px 10px;'>{4}</td>
            </tr> ";

            try
            {
                string upstream =
                    string.IsNullOrEmpty(Convert.ToString(ConfigurationManager.AppSettings["EnterpriseUpstream"]))
                        ? "Upstream"
                        : Convert.ToString(ConfigurationManager.AppSettings["EnterpriseUpstream"]);
                var opuIds = EnterpriseHelper.GetListEnterpriseIdByEnterpriseNameParent(unitOfWork, upstream);

                var query = unitOfWork.UAUCReportRepository.GetQuery()
                    .Where(c => c.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingEndorsement &&
                                !opuIds.Contains(c.MDEnterpriseId));

                var workflowTaskQuery = unitOfWork.WorkflowTaskViewRepository.GetQuery();
                var userQuery = unitOfWork.UserRepository.GetQuery(true);
                var joinedQuery = (from q in query
                                   join u in userQuery on q.EndorserUserId equals u.Id into temp
                                   from u in temp.DefaultIfEmpty()
                                   join t in workflowTaskQuery on q.Id equals t.RecordId into temp2
                                   from t in temp2.OrderByDescending(c => c.InsertedAt).Take(1).DefaultIfEmpty()
                                   select new UaucReportViewModel()
                                   {
                                       Id = q.Id,
                                       ReportNo = q.ReportNo,
                                       Status = q.Status,
                                       MDEnterpriseId = q.MDEnterpriseId,
                                       EndorserEmail = u.Email,
                                       EndorserDisplayName = u.DisplayName,
                                       EndorserUserId = q.EndorserUserId,
                                       ActionBy = t != null ? t.From : string.Empty,
                                       ActionDate = t != null ? t.InsertedAt : (DateTime?)null,
                                   }).ToList();

                var uaucReportList = joinedQuery;
                var mdEmailSendings = unitOfWork.MdEmailSettingRepository.GetQuery()
                    .Where(c => !opuIds.Contains(c.MDEnterpriseId));

                var allMdEnterpriseParentIds = unitOfWork.MDEnterpriseRepository.GetQuery(true)
                    .Where(c => c.EnterpriseParentId.HasValue).Select(c => c.EnterpriseParentId.Value).ToList();
                var allMdEnterpriseOpudIds = unitOfWork.MDEnterpriseRepository.GetQuery(true)
                    .Where(c => !allMdEnterpriseParentIds.Contains(c.Id) && !opuIds.Contains(c.Id)).Select(c => c.Id)
                    .ToList();

                foreach (var opuId in allMdEnterpriseOpudIds)
                {
                    var emailSending = mdEmailSendings.FirstOrDefault(c => c.MDEnterpriseId == opuId);
                    if ((emailSending != null && emailSending.SendingTime == DateTime.Now.ToString("hh") &&
                         emailSending.HourPeriods == DateTime.Now.ToString("tt")) ||
                        (emailSending == null && DateTime.Now.Hour == 8))
                    {
                        var lstEmails = uaucReportList.Where(c => c.MDEnterpriseId == opuId)
                            .Select(c => c.EndorserEmail).Distinct().ToList();
                        if (lstEmails.Any())
                        {
                            var bodyTable = string.Empty;
                            foreach (var endorserEmail in lstEmails)
                            {
                                foreach (var uauc in uaucReportList.Where(c =>
                                             c.EndorserEmail == endorserEmail && c.MDEnterpriseId == opuId).ToList())
                                {
                                    var link = url + uauc.Id;
                                    bodyTable += string.Format(RowTemplate, link, uauc.ReportNo, uauc.ActionBy,
                                        uauc.ActionDate != null
                                            ? uauc.ActionDate.Value.ToString(Constant.DateTimeFormat)
                                            : null, uauc.EndorserDisplayName);
                                }

                            }

                            var emailBody = string.Format(EmailBodyTemplate, bodyTable);

                            unitOfWork.EmailQueueRepository.Add(new EmailQueue
                            {
                                ReceiverEmails = string.Join(";", lstEmails),
                                EmailTitle = emailSubject,
                                EmailContent = emailBody,

                                IsBodyHtml = true,
                                TrialCount = 0,
                                IsDeleted = false,
                            });
                        }
                    }
                }

                await unitOfWork.SaveChangesAsync();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }

        #endregion
    }
}
