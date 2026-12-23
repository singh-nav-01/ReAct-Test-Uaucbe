using Autofac;
using log4net;
using Petronas.Core.Common;
using Petronas.Core.Extensions;
using Petronas.Core.Helpers;
using Petronas.Workflow.Base;
using System;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.ActionItem.Parameter
{
    public class CustomParam : WorkflowParamBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");

        public CustomParam(IComponentContext container) : base(container)
        {
            ilog.Info("Runing Custom Param ");
        }

        public override async Task<object> DataModel()
        {
            ilog.Info("Init param model ");
            string url = ConfigurationManager.AppSettings["ClientURL"];

            var uaucReportId = Guid.Parse(GetPropValue(WorkflowExecutionParam.UpdatingData, "UAUCReportId").ToString());
            var uaucReport = UnitOfWork.UAUCReportRepository
                .GetQuery()
                .FirstOrDefault(c => c.Id == uaucReportId);

            var task = UnitOfWork.WorkflowTaskViewRepository.GetQuery()
                .Where(t => t.RecordId == WorkflowExecutionParam.RecordId)
                .OrderByDescending(t => t.InsertedAt)
                .FirstOrDefault();

            var actionItemNo = string.Empty;
            var location = string.Empty;
            var exactLocation = string.Empty;
            var findingDetails = string.Empty;
            var runningNumber = Convert.ToString(GetPropValue(WorkflowExecutionParam.UpdatingData, "RunningNumber"));
            if (uaucReport != null && !string.IsNullOrEmpty(runningNumber))
            {
                actionItemNo = !string.IsNullOrWhiteSpace(uaucReport.ReportNo)
                    ? string.Format(Constant.UAUC.ReferenceNoFormat.ActionItemNo, uaucReport.ReportNo, runningNumber)
                    : Constant.System.SystemGeneratedOnSave;
                exactLocation = uaucReport.ExactLocation;
                location = await UnitOfWork.MDLocationRepository.GetQuery(t => t.Id == uaucReport.LocationId)
                    .Select(t => t.Name).FirstOrDefaultAsync();
            }

            var findingId = GetPropValue(WorkflowExecutionParam.UpdatingData, "FindingId") != null
                ? GetPropValue(WorkflowExecutionParam.UpdatingData, "FindingId").ToString()
                : string.Empty;

            try
            {
                var finding = await UnitOfWork.FindingRepository.GetByIdAsync(Guid.Parse(findingId));
                findingDetails = finding != null ? finding.FindingDetails : string.Empty;
            }
            catch
            {
                // ignored
            }

            var actionItemId = !string.IsNullOrEmpty(Convert.ToString(WorkflowExecutionParam.RecordId))
                ? Convert.ToString(WorkflowExecutionParam.RecordId)
                : string.Empty;

            var attachments = await StorageUnitOfWork.AttachmentRepository.GetQuery(t => t.ReferenceId == uaucReportId)
                .Select(t => new
                {
                    Name = t.FileName,
                    t.Id
                }).ToListAsync();

            var attachmentHtml = string.Empty;
            attachments.ForEach(t => attachmentHtml += $"<a target='_blank' href='{CommonHelper.GetServerApiUrl()}/api/v1/attachment/download/{t.Id}'>{t.Name}</a><br />");

            var model = new ActionItemParamModel
            {
                ActionItemVerifierId = GetPropValue(WorkflowExecutionParam.UpdatingData, "ActionVerifierId") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "ActionVerifierId").ToString()
                    : string.Empty,
                ActionPartyId = GetPropValue(WorkflowExecutionParam.UpdatingData, "ActionPartyId") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "ActionPartyId").ToString()
                    : string.Empty,
                EndorserUserId = uaucReport != null ? Convert.ToString(uaucReport.EndorserUserId) : string.Empty,
                UAUCReportId = GetPropValue(WorkflowExecutionParam.UpdatingData, "UAUCReportId") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "UAUCReportId").ToString()
                    : string.Empty,
                FindingId = findingId,
                ActionItemId = actionItemId,
                ReassignedActionPartyId =
                    GetPropValue(WorkflowExecutionParam.UpdatingData, "ReassignedActionPartyId") != null
                        ? GetPropValue(WorkflowExecutionParam.UpdatingData, "ReassignedActionPartyId").ToString()
                        : string.Empty,
                ReassignmentApproverId =
                    GetPropValue(WorkflowExecutionParam.UpdatingData, "ReassignmentApproverId") != null
                        ? GetPropValue(WorkflowExecutionParam.UpdatingData, "ReassignmentApproverId").ToString()
                        : string.Empty,
                ActionItemNo = actionItemNo,
                Link = url + "/web/uauc-report/details/" + uaucReportId + "?tab=Action Item" + "&findingId=" +
                       findingId + "&actionItemId=" + actionItemId,
                ReportNo = uaucReport != null ? uaucReport.ReportNo : string.Empty,
                Task = task != null
                    ? !string.IsNullOrEmpty(task.RequireAction) ? task.RequireAction : string.Empty
                    : "Require Completing",
                ActionBy = task != null ? !string.IsNullOrEmpty(task.From) ? task.From : string.Empty : SignInManager.CurrentUserName,
                ActionDate = task != null ? task.InsertedAt.ConvertToLocalTimeString(Constant.DateTimeFormat) : DateTime.Now.ToUniversalTime().ConvertToLocalTimeString(Constant.DateTimeFormat),
                Status = WorkflowExecutionParam.NextStatus,
                AssignedBy = task != null ? !string.IsNullOrEmpty(task.From) ? task.From : string.Empty : string.Empty,
                Recommendation = GetPropValue(WorkflowExecutionParam.UpdatingData, "Recommendation") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "Recommendation").ToString()
                    : string.Empty,
                ActionItemDueDate = GetPropValue(WorkflowExecutionParam.UpdatingData, "DueDate") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "DueDate").ToString()
                    : string.Empty,
                Location = !string.IsNullOrEmpty(location) ? location : GetPropValue(WorkflowExecutionParam.UpdatingData, "Location") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "Location").ToString()
                    : string.Empty,
                ExactLocation = !string.IsNullOrEmpty(exactLocation) ? exactLocation : GetPropValue(WorkflowExecutionParam.UpdatingData, "ExactLocation") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "ExactLocation").ToString()
                    : string.Empty,
                FindingDetails = !string.IsNullOrEmpty(findingDetails) ? findingDetails : GetPropValue(WorkflowExecutionParam.UpdatingData, "FindingDetails") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "FindingDetails").ToString()
                    : string.Empty,
                DueDateDisplay = GetPropValue(WorkflowExecutionParam.UpdatingData, "DueDateDisplay") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "DueDateDisplay").ToString()
                    : string.Empty,
                ActionDescription = GetPropValue(WorkflowExecutionParam.UpdatingData, "ActionDescription") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "ActionDescription").ToString()
                    : string.Empty,
                Attachment = attachmentHtml,
                RevisedDueDateDisplay = GetPropValue(WorkflowExecutionParam.UpdatingData, "RevisedDueDate") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "RevisedDueDate").ToString()
                    : string.Empty,
                Remarks = string.IsNullOrEmpty(WorkflowExecutionParam.UserRemark) ? string.Empty : WorkflowExecutionParam.UserRemark
            };
            return model;
        }
    }
}
