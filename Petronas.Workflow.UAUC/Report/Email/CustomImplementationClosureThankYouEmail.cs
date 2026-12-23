using Autofac;
using log4net;
using Petronas.Workflow.Base;
using Petronas.Workflow.UAUC.Helper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.Report.Email
{
    public class CustomImplementationClosureThankYouEmail : WorkflowEmailBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        public CustomImplementationClosureThankYouEmail(IComponentContext context) : base(context)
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

            var isUnsafeCondition = GetPropValue(WorkflowExecutionParam.UpdatingData, "IsUnsafeCondition") != null
                   ? Convert.ToBoolean(GetPropValue(WorkflowExecutionParam.UpdatingData, "IsUnsafeCondition"))
                   : false;

            var isHse = GetPropValue(WorkflowExecutionParam.UpdatingData, "IsHse") != null
                   ? Convert.ToBoolean(GetPropValue(WorkflowExecutionParam.UpdatingData, "IsHse"))
                   : false;

            return isUnsafeCondition && !isHse;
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
