using Autofac;
using log4net;
using Petronas.Core.Common;
using Petronas.Workflow.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.ActionItem.Actor
{
    public class CustomShareToOtherLocationActor : WorkflowActorBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        public CustomShareToOtherLocationActor(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Custom Share To Other LocationActor ");
        }

        public override async Task<List<Guid>> UserIds()
        {
            var recordId = WorkflowExecutionParam.RecordId;
            var actionItem = GetActionItem(recordId);
            var locations = UnitOfWork.ActionItemRecommendedLocationRepository
                .GetQuery()
                .Where(x => x.ActionItemId == actionItem.Id)
                .Select(x => new
                {
                    x.LocationId,
                    x.IsORCF
                })
                .ToList();
            var lstUserUAUCEndorser = GetUserIdsInRole(Constant.UserRole.UAUCEndorser);
            var locationIds = locations
                .Select(x => x.LocationId)
                .ToList();

            var listUser = UnitOfWork.MDEnterpriseUserMappingRepository.GetQuery()
                .Where(x => (locationIds.Contains(x.MDEnterpriseId) && lstUserUAUCEndorser.Contains(x.UserId)))
                .Select(x => x.UserId)
                .ToList();
            return listUser;
        }

        protected Petronas.Model.Entities.ActionItem GetActionItem(Guid actionId)
        {
            return UnitOfWork.ActionItemRepository.GetById(actionId);
        }

        protected List<Guid> GetUserIdsInRole(string roleName)
        {
            var userInRole = UnitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery()
                .Where(x => x.RoleGroupProperty.Role.Name.ToLower().Equals(roleName) && x.IsActive)
                .Select(x => x.UserId).ToList();
            return userInRole;
        }
    }
}
