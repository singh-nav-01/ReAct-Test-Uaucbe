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
    public class UpdateActivityHandler : BaseHandler, ICommandHandler<CreateUpdateActivityCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;

        public UpdateActivityHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public bool Execute(CreateUpdateActivityCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(CreateUpdateActivityCommand request)
        {
            var mdEnterpriseId = _signInManager.ListSelectedOpuIds.FirstOrDefault();
            var mdEnterpriseIds = EnterpriseHelper.GetListEnterpriseIdByEnterpriseIdParent(unitOfWork, mdEnterpriseId);

            //
            var mdEnterpriseGroupId = unitOfWork.MDEnterpriseRepository.GetQuery(true)
                .Where(c => c.EnterpriseParentId == null).Select(c => c.Id).FirstOrDefault();

            var allMdEnterpriseParentIds = unitOfWork.MDEnterpriseRepository.GetQuery(true)
                .Where(c => c.EnterpriseParentId.HasValue).Select(c => c.EnterpriseParentId.Value).ToList();

            var allMdEnterpriseOpudIds = unitOfWork.MDEnterpriseRepository.GetQuery(true)
                .Where(c => !allMdEnterpriseParentIds.Contains(c.Id)).Select(c => c.Id).ToList();
            //

            var mdActivities = unitOfWork.MDActivityRepository.GetQuery(true);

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

            var checkRoleUserOpuAdministrator = Petronas.Domain.Helpers.UserHelper.CheckRoleGroupProperty(unitOfWork,
                Constant.UserRole.OPUAdministrator, userId, mdEnterpriseId);

            switch (typelevel)
            {
                case Constant.TypeLevelActivity.Master:

                    if (!lstCurrentUserRoleName.Contains(Constant.UserRole.UAUCAdministrator) &&
                         !lstCurrentUserRoleName.Contains(Constant.UserRole.SystemAdministrator))
                    {
                        throw new ArgumentException(
                            $"Current user doesn't have permission so this activity cannot be added or edited! Please try again!");
                    }

                    break;

                case Constant.TypeLevelActivity.BU:

                    if (!lstCurrentUserRoleName.Contains(Constant.UserRole.BUAdministrator) &&
                         !lstCurrentUserRoleName.Contains(Constant.UserRole.SystemAdministrator))
                    {
                        throw new ArgumentException(
                            $"Current user doesn't have permission so this activity cannot be added or edited! Please try again!");
                    }

                    break;

                case Constant.TypeLevelActivity.OPU:

                    if (!checkRoleUserOpuAdministrator &&
                        !lstCurrentUserRoleName.Contains(Constant.UserRole.SystemAdministrator))
                    {
                        throw new ArgumentException(
                            $"Current user doesn't have permission so this activity cannot be added or edited! Please try again!");
                    }

                    break;

                default:
                    break;
            }

            if (request.Id.HasValue && request.Id != Guid.Empty)
            {

                var activity = await unitOfWork.MDActivityRepository.GetByIdAsync(request.Id.Value);

                activity.Description = request.Description;
                activity.Name = request.Activity;
                activity.IsActive = request.IsActive.GetValueOrDefault();
                activity.ParentEnterpriseActivityId = null;
                activity.TypeLevel = typelevel;

                unitOfWork.MDActivityRepository.Update(activity);

                //update list child
                var lstActivityIds = new List<Guid>();
                var childActivityIds = GetAllChildActivity(unitOfWork, lstActivityIds, activity.Id);

                foreach (var item in childActivityIds)
                {
                    var activityItem = mdActivities.FirstOrDefault(c => c.Id == item);
                    if (activityItem != null)
                    {
                        activityItem.Description = request.Description;
                        activityItem.Name = request.Activity;
                        activityItem.IsActive = request.IsActive.GetValueOrDefault();
                        activityItem.TypeLevel = typelevel;
                        unitOfWork.MDActivityRepository.Update(activityItem);
                    }
                }

            }
            else
            {
                var isExisted = await unitOfWork.MDActivityRepository.GetQuery(true)
                    .AnyAsync(x => x.Name == request.Activity && x.MDEnterpriseId == mdEnterpriseId);

                if (isExisted)
                {
                    throw new ArgumentException($"The activity name already exists.");
                }


                var mdEnterpriseSelecteds = unitOfWork.MDEnterpriseRepository.GetQuery(true)
                    .Where(c => mdEnterpriseIds.Contains(c.Id)).ToList();

                var mdEnterpriseExistedIds = unitOfWork.MDActivityRepository.GetQuery(true)
                        .Where(c => c.Name == request.Activity).Select(c => c.MDEnterpriseId).ToList();


                AddActivity(mdEnterpriseGroupId, allMdEnterpriseOpudIds,
                    mdEnterpriseSelecteds, mdEnterpriseExistedIds, mdEnterpriseId, null,
                    request, typelevel);
            }

            return await unitOfWork.SaveChangesAsync() > 0;

        }


        public void AddActivity(Guid mdEnterpriseGroupId, List<Guid> allMdEnterpriseOpudIds, List<Model.Entities.MDEnterprise> mdEnterpriseSelecteds, List<Guid> mdEnterpriseExistedIds, Guid mdEnterpriseId, Guid? referenceId, CreateUpdateActivityCommand request, string typelevel)
        {
            var isCheck = mdEnterpriseExistedIds.Contains(mdEnterpriseId);
            if (isCheck)
            {
                return;
            }
            var entity = new Model.Entities.MDActivity
            {
                Id = Guid.NewGuid(),
                Name = request.Activity,
                Description = request.Description,
                TypeLevel = typelevel,
                IsActive = request.IsActive.GetValueOrDefault(),
                ParentEnterpriseActivityId = referenceId,
                MDEnterpriseId = mdEnterpriseId
            };
            unitOfWork.MDActivityRepository.Add(entity);

            foreach (var item in mdEnterpriseSelecteds.Where(c => c.EnterpriseParentId == mdEnterpriseId))
            {
                AddActivity(mdEnterpriseGroupId, allMdEnterpriseOpudIds,
                    mdEnterpriseSelecteds, mdEnterpriseExistedIds, item.Id, entity.Id,
                    request, typelevel);
            }
        }

        public static List<Guid> GetAllChildActivity(IPetronasUnitOfWork unitOfWork, List<Guid> lstActivityIds, Guid parentId)
        {

            var lstChildQuery = unitOfWork.MDActivityRepository.GetQuery(true)
                .Where(l => l.ParentEnterpriseActivityId.HasValue && l.ParentEnterpriseActivityId == parentId)
                .Select(t => t.Id);

            var lstChildIds = lstChildQuery.ToList();


            if (lstChildIds.Any())
            {
                foreach (var child in lstChildIds)
                {
                    lstActivityIds.Add(child);
                    parentId = child;
                    GetAllChildActivity(unitOfWork, lstActivityIds, child);
                }
            }

            return lstActivityIds;

        }
    }
}
