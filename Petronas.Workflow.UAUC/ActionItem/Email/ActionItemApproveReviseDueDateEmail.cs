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
    public class ActionItemApproveReviseDueDateEmail : WorkflowEmailBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");

        public ActionItemApproveReviseDueDateEmail(IPetronasUnitOfWork unitOfWork, IComponentContext context)
            : base(context)
        {
            ilog.Info("Running Action Item Approve Revise Due Date Email ");
        }

        public override async Task<bool> IsSendEmail()
        {
            string upstream =
                string.IsNullOrEmpty(Convert.ToString(ConfigurationManager.AppSettings["EnterpriseUpstream"]))
                    ? "Upstream"
                    : Convert.ToString(ConfigurationManager.AppSettings["EnterpriseUpstream"]);
            var opuIds = WorkflowUaucHelper.GetListEnterpriseIdByEnterpriseNameParent(UnitOfWork, upstream);
            var mdEnterpriseId =
                Guid.Parse(GetPropValue(WorkflowExecutionParam.UpdatingData, "MDEnterpriseId").ToString());
            if (opuIds.Any() && opuIds.Contains(mdEnterpriseId))
            {
                return false;
            }

            var preStatus = GetPropValue(WorkflowExecutionParam.UpdatingData, "Status") != null
                ? GetPropValue(WorkflowExecutionParam.UpdatingData, "Status").ToString()
                : string.Empty;

            return preStatus ==
                   Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.PendingRevisedDueDateApproval;
        }

        protected override async Task<object> GetEmailModel()
        {
            var obj =
               WorkflowExecutionParam.ParamDatas["Model"];
            var model = (ActionItemParamModel)obj;

            string url = ConfigurationManager.AppSettings["ClientURL"];

            var uaucReportId = Guid.Parse(GetPropValue(WorkflowExecutionParam.UpdatingData, "UAUCReportId").ToString());

            var findingId = GetPropValue(WorkflowExecutionParam.UpdatingData, "FindingId") != null
                ? GetPropValue(WorkflowExecutionParam.UpdatingData, "FindingId").ToString()
                : string.Empty;

            var actionItemId = !string.IsNullOrEmpty(Convert.ToString(WorkflowExecutionParam.RecordId))
                ? Convert.ToString(WorkflowExecutionParam.RecordId)
                : string.Empty;

            switch (WorkflowStateEmail.EmailTemplateName)
            {
                case "Action Item has been submitted":
                case "Action item un-verified notification":
                case "Reassign Action Party Approval Notification": //13
                case "Revert re-assign action party notification":
                case "Revert Revised Due Date notification": //16
                case "Due Date Extension Approval Notification":
                    model.Task = "Require Completing";
                    break;
                case "Action item verified notification":
                case "Action item cancellation approval notification":
                    model.Task = "";
                    break;
                case "Action item completed notification":
                    model.Task = "Require Verifying";
                    break;
                case "Request re-assign action party notification":
                case "Request revised due date notification":
                    model.Task = "Require Approval/ Reverting";
                    break;
            }

            var actionPartyId = Convert.ToString(GetPropValue(WorkflowExecutionParam.UpdatingData, "ActionPartyId")) ?? string.Empty;
            var actionPartyUserName = string.Empty;
            if (!string.IsNullOrEmpty(actionPartyId))
            {
                var partUserGuid = Guid.Parse(actionPartyId);
                actionPartyUserName = (await UnitOfWork.UserRepository.GetByIdAsync(partUserGuid))?.DisplayName;
            }

            model.ActionParty = actionPartyUserName;

            var dueDate = GetPropValue(WorkflowExecutionParam.UpdatingData, "DueDate") != null
                             ? GetPropValue(WorkflowExecutionParam.UpdatingData, "DueDate").ToString()
                             : string.Empty;

            model.DueDateDisplay = !string.IsNullOrEmpty(dueDate)
                                        ? Convert.ToDateTime(dueDate).ToString(Constant.DateFormatExcel)
                                        : string.Empty;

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
