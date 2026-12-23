using Autofac;
using log4net;
using Petronas.Core.Common;
using Petronas.Workflow.Base;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.ActionItem.Actor
{
    public class CustomUAUCAdminActor : WorkflowActorBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        public CustomUAUCAdminActor(IComponentContext context) : base(context)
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

            var role = await UnitOfWork.RoleRepository
               .GetQuery()
               .Where(m => m.Name == Constant.UserRole.UAUCAdministrator).FirstOrDefaultAsync();
            var userRoleIds = role.Users.Select(c => c.UserId).ToList();

            var userIds = await UnitOfWork.MDEnterpriseUserMappingRepository.GetQuery()
                .Where(c => userRoleIds.Contains(c.UserId) && c.MDEnterpriseId == mdEnterpriseId).Select(c => c.UserId).ToListAsync();

            return userIds;
        }
    }
}
