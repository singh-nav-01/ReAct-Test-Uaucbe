using Autofac;
using log4net;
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
    public class ActionItemApproveCancellation : WorkflowEmailBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        private readonly IPetronasUnitOfWork _unitOfWork;
        public ActionItemApproveCancellation(IPetronasUnitOfWork unitOfWork, IComponentContext context)
            : base(context)
        {
            this._unitOfWork = unitOfWork;
            ilog.Info("Running Action Item Approve Cancellation");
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

            var recordId = WorkflowExecutionParam.RecordId;
            var actionItem = GetActionItem(recordId);
            var workflowInstance = _unitOfWork.WorkflowInstanceRepository
                .GetQuery()
                .Where(x => x.RecordId == recordId)
                .OrderByDescending(wih => wih.InsertedAt)
                .FirstOrDefault();
            return workflowInstance != null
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
    }
}
