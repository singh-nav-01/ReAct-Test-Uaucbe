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
    public class CustomHseManager : WorkflowActorBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        public CustomHseManager(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Custom Actor ");
        }

        public override async Task<List<Guid>> UserIds()
        {
            var mdEnterpriseIdStr = Convert.ToString(GetPropValue(WorkflowExecutionParam.UpdatingData, "MDEnterpriseId"));
            if (!string.IsNullOrEmpty(mdEnterpriseIdStr))
            {
                var role = await UnitOfWork.RoleRepository
                .GetQuery()
                .Where(m => m.Name == Constant.UserRole.UAUCDueDateExtensionApprover).FirstOrDefaultAsync();

                var mdEnterpriseId = Guid.Parse(mdEnterpriseIdStr);

                var roleGroupPropertyId = await UnitOfWork.MDRoleGroupPropertyRepository.GetQuery()
                                  .Where(r => r.MDEnterpriseId == mdEnterpriseId && r.RoleId == role.Id && r.MDLocationId == null)
                                  .Select(r => r.Id).FirstOrDefaultAsync();

                var userIds = new List<Guid>();

                if (roleGroupPropertyId != null)
                {

                    var lstuserIds = await UnitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery()
                       .Where(c => c.RoleGroupPropertyId == roleGroupPropertyId).Select(c => c.UserId).ToListAsync();

                    if (lstuserIds != null && lstuserIds.Any())
                    {
                        var userRoleIds = role.Users.Select(a => a.UserId).ToList();

                        foreach (var userId in lstuserIds)
                        {
                            if (userRoleIds.Contains(userId))
                            {
                                userIds.Add(userId);
                            }
                        }
                        return userIds;
                    }

                }

                return new List<Guid>();
            }
            else
            {
                return new List<Guid>();
            }
        }
    }
}
