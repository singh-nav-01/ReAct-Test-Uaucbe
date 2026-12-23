using Autofac;
using log4net;
using Petronas.Core.Common;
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
    public class CustomImplementationEmail : WorkflowEmailBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        public CustomImplementationEmail(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Custom Email ");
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

            return true;
        }

        protected override async Task<object> GetEmailModel()
        {
            var remark = string.IsNullOrEmpty(WorkflowExecutionParam.UserRemark) ? string.Empty : WorkflowExecutionParam.UserRemark;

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
                    {
                        model.Task = "Require Verifying";
                        remark = GetPropValue(WorkflowExecutionParam.UpdatingData, "CompletionRemark") != null
                                       ? GetPropValue(WorkflowExecutionParam.UpdatingData, "CompletionRemark").ToString()
                                       : string.Empty;
                    }
                    break;
                case "Request re-assign action party notification":
                case "Request revised due date notification":
                    model.Task = "Require Approval/ Reverting";
                    break;
            }

            model.Remarks = remark;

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

            var actionPartyId = Convert.ToString(GetPropValue(WorkflowExecutionParam.UpdatingData, "ActionPartyId")) ?? string.Empty;
            if (WorkflowStateEmail.EmailTemplateName == "Request re-assign action party notification")
            {
                actionPartyId = GetPropValue(WorkflowExecutionParam.UpdatingData, "ReassignedActionPartyId") != null
                                        ? GetPropValue(WorkflowExecutionParam.UpdatingData, "ReassignedActionPartyId").ToString()
                                        : string.Empty;
            }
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

            var revisedDueDate = GetPropValue(WorkflowExecutionParam.UpdatingData, "RevisedDueDate") != null
                   ? GetPropValue(WorkflowExecutionParam.UpdatingData, "RevisedDueDate").ToString()
                   : string.Empty;

            model.RevisedDueDateDisplay = !string.IsNullOrEmpty(revisedDueDate)
                                                ? Convert.ToDateTime(revisedDueDate).ToString(Constant.DateFormatExcel)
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

        protected override bool IsSendToAllInOneEmail()
        {
            return true;
        }
    }
}
