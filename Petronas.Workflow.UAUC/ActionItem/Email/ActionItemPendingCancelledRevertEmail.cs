using Autofac;
using log4net;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Workflow.Base;
using Petronas.Workflow.UAUC.Helper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.ActionItem.Email
{
    public class ActionItemPendingCancelledRevertEmail : WorkflowEmailBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        private readonly IPetronasUnitOfWork unitOfWork;
        public ActionItemPendingCancelledRevertEmail(IPetronasUnitOfWork unitOfWork, IComponentContext context)
            : base(context)
        {
            this.unitOfWork = unitOfWork;
            ilog.Info("Running Action Item Pending Cancelled Revert Email ");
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

            //Need Get Pre State , if Pre State == Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.PendingRevisedDueDateApproval return true
            var preState = UnitOfWork.WorkflowHistoryRepository.GetQuery()
              .Where(a => a.RecordId.Equals(WorkflowExecutionParam.RecordId)).OrderByDescending(t => t.InsertedAt).FirstOrDefault()
              ?.FromState;
            if (preState == Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.PendingCancelledApproval)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        protected override async Task<object> GetEmailModel()
        {
            return WorkflowExecutionParam.ParamDatas;
        }

        protected override async Task<List<Guid>> GetAttachmentIds()
        {
            return new List<Guid>();
        }

    }
}
