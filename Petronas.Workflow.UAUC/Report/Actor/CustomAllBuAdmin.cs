using Autofac;
using log4net;
using Petronas.Core.Common;
using Petronas.Workflow.Base;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.Report.Actor
{
    public class CustomAllBuAdmin : WorkflowActorBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");

        public CustomAllBuAdmin(IComponentContext context) : base(context)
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

            var buAdminIds = await UnitOfWork.MDRoleGroupPropertyRepository
                .GetQuery(x => x.MDEnterpriseId == mdEnterpriseId
                            && x.Role.Name == Constant.UserRole.BUAdministrator)
                .SelectMany(x => x.RoleGroupPropertyUserMappings.Select(y => y.UserId))
                .ToListAsync();

            return buAdminIds;
        }
    }
}
