using Autofac;
using log4net;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure.DapperRepo;
using Petronas.Workflow.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.ActionItem.Actor
{
    public class CustomSystemAdminActor : WorkflowActorBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        public CustomSystemAdminActor(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Custom Actor ");
        }

        public override async Task<List<Guid>> UserIds()
        {
            var mdEnterpriseId = SignInManager.ListSelectedOpuIds.FirstOrDefault();

            var mdEnterpriseIdStr = Convert.ToString(GetPropValue(WorkflowExecutionParam.UpdatingData, "MDEnterpriseId"));
            if (!string.IsNullOrEmpty(mdEnterpriseIdStr))
            {
                mdEnterpriseId = Guid.Parse(mdEnterpriseIdStr);
            }

            var lstValidRoles = new List<string>
            {
                Constant.UserRole.SystemAdministrator,
                Constant.UserRole.OPUAdministrator,
            };

            var repo = new TaskRepository();

            var lstUserIds = (await repo.GetUserIdInRoles(mdEnterpriseId, lstValidRoles)).ToList();

            return lstUserIds;
        }
    }
}
