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
    public class ActionItemSubmittedEmail : WorkflowEmailBase
    {
        private ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        private readonly IPetronasUnitOfWork _unitOfWork;
        public ActionItemSubmittedEmail(IPetronasUnitOfWork unitOfWork, IComponentContext context) : base(context)
        {
            this._unitOfWork = unitOfWork;
            ilog.Info("Runing Action Item Submitted Email ");
        }

        public override async Task<bool> IsSendEmail()
        {
            string upstream = string.IsNullOrEmpty(Convert.ToString(ConfigurationManager.AppSettings["EnterpriseUpstream"])) ? "Upstream" : Convert.ToString(ConfigurationManager.AppSettings["EnterpriseUpstream"]);
            var opuIds = WorkflowUaucHelper.GetListEnterpriseIdByEnterpriseNameParent(UnitOfWork, upstream);
            var mdEnterpriseId = Guid.Parse(GetPropValue(WorkflowExecutionParam.UpdatingData, "MDEnterpriseId").ToString());
            if (opuIds.Count() > 0 && opuIds.Contains(mdEnterpriseId))
            {
                return false;
            }

            var recordId = WorkflowExecutionParam.RecordId;
            var actionItem = GetActionItem(recordId);
            var workflowInstance = _unitOfWork.WorkflowInstanceRepository
                .GetQuery()
                .Where(x => x.RecordId == recordId)
                .OrderByDescending(wih => wih.InsertedAt)
                .FirstOrDefault();
            var status = _unitOfWork.WorkflowStateRepository.GetQuery()
                .FirstOrDefault(x => x.Id == workflowInstance.WorkflowStateId);
            return workflowInstance != null
                   && (Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionSubmitted.Equals(
                       status?.InternalName) || Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.Draft.Equals(
                           status?.InternalName))
                   && actionItem != null;
        }

        protected override async Task<object> GetEmailModel()
        {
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
