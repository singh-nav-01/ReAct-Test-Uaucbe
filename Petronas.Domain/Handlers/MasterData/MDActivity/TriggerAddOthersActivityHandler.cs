using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDActivity;
using Petronas.Domain.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDActivity
{
    public class TriggerAddOthersActivityHandler : BaseHandler, ICommandHandler<TriggerAddOthersActivityCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;

        public TriggerAddOthersActivityHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;

        }

        public bool Execute(TriggerAddOthersActivityCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(TriggerAddOthersActivityCommand request)
        {
            var mdEnterpriseId = unitOfWork.MDEnterpriseRepository.GetQuery().Where(e => e.Name == Constant.EnterpriseName.PetronasGroup).FirstOrDefault().Id;
            var mdEnterpriseIds = EnterpriseHelper.GetListEnterpriseIdByEnterpriseIdParent(unitOfWork, mdEnterpriseId);

            var mdEnterpriseGroupId = unitOfWork.MDEnterpriseRepository.GetQuery(true)
                .Where(c => c.EnterpriseParentId == null).Select(c => c.Id).FirstOrDefault();

            var allMdEnterpriseParentIds = unitOfWork.MDEnterpriseRepository.GetQuery(true)
                .Where(c => c.EnterpriseParentId.HasValue).Select(c => c.EnterpriseParentId.Value).ToList();

            var allMdEnterpriseOpudIds = unitOfWork.MDEnterpriseRepository.GetQuery(true)
                .Where(c => !allMdEnterpriseParentIds.Contains(c.Id)).Select(c => c.Id).ToList();


            Guid userId = _signInManager.CurrentUserId;

            List<Guid> CurrentuserRoleIds = await unitOfWork.UserRepository.GetQuery()
                .Where(t => t.Id == userId)
                .SelectMany(t => t.Roles.Select(r => r.RoleId))
                .ToListAsync();

            List<string> lstCurrentUserRoleName = await unitOfWork.RoleRepository.GetQuery()
                .Where(a => CurrentuserRoleIds.Contains(a.Id))
                .Select(b => b.Name).ToListAsync();

            var typelevel = String.Empty;

            if (mdEnterpriseId == mdEnterpriseGroupId)
            {
                typelevel = Constant.TypeLevelActivity.Master;
            }
            else if (allMdEnterpriseOpudIds.Contains(mdEnterpriseId))
            {
                typelevel = Constant.TypeLevelActivity.OPU;
            }
            else
            {
                typelevel = Constant.TypeLevelActivity.BU;
            }

            var checkRoleUserOPUAdministrator = Petronas.Domain.Helpers.UserHelper.CheckRoleGroupProperty(unitOfWork,
                 Constant.UserRole.OPUAdministrator, userId, mdEnterpriseId);

            if (((typelevel == Constant.TypeLevelActivity.Master) &&
                 (!lstCurrentUserRoleName.Contains(Constant.UserRole.UAUCAdministrator) &&
                  !lstCurrentUserRoleName.Contains(Constant.UserRole.SystemAdministrator))) ||
                ((typelevel == Constant.TypeLevelActivity.BU) &&
                 (!lstCurrentUserRoleName.Contains(Constant.UserRole.BUAdministrator) &&
                  !lstCurrentUserRoleName.Contains(Constant.UserRole.SystemAdministrator))) ||
                ((typelevel == Constant.TypeLevelActivity.OPU) &&
                 (!checkRoleUserOPUAdministrator &&
                  !lstCurrentUserRoleName.Contains(Constant.UserRole.SystemAdministrator))))
            {
                throw new ArgumentException(
                    $"Current user doesn't have permission so this activity cannot be added or edited! Please try again!");
            }

            var isExisted = await unitOfWork.MDActivityRepository.GetQuery(true)
                .AnyAsync(x => x.Name == "Others" && x.MDEnterpriseId == mdEnterpriseId);

            if (isExisted)
            {
                throw new ArgumentException($"The activity name already exists.");
            }


            var mdEnterpriseSelecteds = unitOfWork.MDEnterpriseRepository.GetQuery(true)
                    .Where(c => mdEnterpriseIds.Contains(c.Id)).ToList();

            var mdEnterpriseExistedIds = unitOfWork.MDActivityRepository.GetQuery(true)
                        .Where(c => c.Name == "Others").Select(c => c.MDEnterpriseId).ToList();


            AddActivity(mdEnterpriseGroupId, allMdEnterpriseOpudIds,
                     mdEnterpriseSelecteds, mdEnterpriseExistedIds, mdEnterpriseId, null,
                      typelevel);


            return await unitOfWork.SaveChangesAsync() > 0;
        }

        public void AddActivity(Guid mdEnterpriseGroupId, List<Guid> allMdEnterpriseOpudIds, List<Model.Entities.MDEnterprise> mdEnterpriseSelecteds, List<Guid> mdEnterpriseExistedIds, Guid mdEnterpriseId, Guid? referenceId, string typelevel)
        {
            var isCheck = mdEnterpriseExistedIds.Contains(mdEnterpriseId);
            if (isCheck)
            {
                return;
            }
            var entity = new Model.Entities.MDActivity
            {
                Id = Guid.NewGuid(),
                Name = "Others",
                Description = "Others",
                TypeLevel = typelevel,
                IsActive = true,
                ParentEnterpriseActivityId = referenceId,
                MDEnterpriseId = mdEnterpriseId
            };
            unitOfWork.MDActivityRepository.AddWithoutLog(entity);

            foreach (var item in mdEnterpriseSelecteds.Where(c => c.EnterpriseParentId == mdEnterpriseId))
            {
                AddActivity(mdEnterpriseGroupId, allMdEnterpriseOpudIds,
                    mdEnterpriseSelecteds, mdEnterpriseExistedIds, item.Id, entity.Id,
                    typelevel);
            }
        }
    }
}
