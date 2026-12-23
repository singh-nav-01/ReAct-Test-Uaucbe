using Autofac;
using log4net;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Workflow.Base;
using Petronas.Workflow.UAUC.ActionItem.Parameter;
using Petronas.Workflow.UAUC.Helper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.ActionItem.Email
{
    public class ActionItemApproveRevisedActionPartyEmail : WorkflowEmailBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");

        public ActionItemApproveRevisedActionPartyEmail(IPetronasUnitOfWork unitOfWork, IComponentContext context)
            : base(context)
        {
            ilog.Info("Running Action Item Approve Revised Action Party Email ");
        }

        public override async Task<bool> IsSendEmail()
        {
            string upstream = string.IsNullOrEmpty(Convert.ToString(ConfigurationManager.AppSettings["EnterpriseUpstream"])) ? "Upstream" : Convert.ToString(ConfigurationManager.AppSettings["EnterpriseUpstream"]);
            var opuIds = WorkflowUaucHelper.GetListEnterpriseIdByEnterpriseNameParent(UnitOfWork, upstream);
            var mdEnterpriseId = Guid.Parse(GetPropValue(WorkflowExecutionParam.UpdatingData, "MDEnterpriseId").ToString());
            if (opuIds.Any() && opuIds.Contains(mdEnterpriseId))
            {
                return false;
            }

            var preStatus = GetPropValue(WorkflowExecutionParam.UpdatingData, "Status") != null
                ? GetPropValue(WorkflowExecutionParam.UpdatingData, "Status").ToString()
                : string.Empty;

            return preStatus ==
                   Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.PendingReassignActionPartyApproval;
        }

        protected override async Task<object> GetEmailModel()
        {
            var obj =
               WorkflowExecutionParam.ParamDatas["Model"];

            var model = (ActionItemParamModel)obj;

            string url = ConfigurationManager.AppSettings["ClientURL"];

            var findingId = GetPropValue(WorkflowExecutionParam.UpdatingData, "FindingId") != null
                ? GetPropValue(WorkflowExecutionParam.UpdatingData, "FindingId").ToString()
                : string.Empty;

            var actionItemId = !string.IsNullOrEmpty(Convert.ToString(WorkflowExecutionParam.RecordId))
                ? Convert.ToString(WorkflowExecutionParam.RecordId)
                : string.Empty;

            model.Task = "Require Completing";

            model.Remarks = string.IsNullOrEmpty(WorkflowExecutionParam.UserRemark) ? string.Empty : WorkflowExecutionParam.UserRemark;
            model.DueDateDisplay = GetPropValue(WorkflowExecutionParam.UpdatingData, "DueDateDisplay") != null
                   ? GetPropValue(WorkflowExecutionParam.UpdatingData, "DueDateDisplay").ToString()
                   : string.Empty;

            var uaucReportId = Guid.Parse(GetPropValue(WorkflowExecutionParam.UpdatingData, "UAUCReportId").ToString());
            var uaucReport = UnitOfWork.UAUCReportRepository
                .GetQuery()
                .FirstOrDefault(c => c.Id == uaucReportId);

            if (uaucReport != null)
            {
                if (uaucReport.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Endorsed)
                    model.UserRole = "UAUC Endorser";
                if (uaucReport.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Approved)
                    model.UserRole = "UAUC Resumption Authority";
            }

            model.Link = url + "/web/uauc-report/details/" + uaucReportId + "?tab=Action Item" + "&findingId=" +
                       findingId + "&actionItemId=" + actionItemId;

            WorkflowExecutionParam.ParamDatas["Model"] = model;

            return WorkflowExecutionParam.ParamDatas;
        }

        protected override async Task<List<Guid>> GetAttachmentIds()
        {
            return new List<Guid>();
        }
    }
}
