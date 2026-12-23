using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDCheckList;
using Petronas.Domain.Helpers;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDCheckList
{
    public class UpdateChildCheckListHandler : BaseHandler, ICommandHandler<CreateUpdateChildCheckListCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        public UpdateChildCheckListHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }
        public bool Execute(CreateUpdateChildCheckListCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(CreateUpdateChildCheckListCommand request)
        {
            if (!request.ParentId.HasValue)
            {
                throw new ArgumentException("The ParentId not value.");
            }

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

            var mdCheckLists = unitOfWork.MDCheckListRepository.GetQuery(true);

            Guid userId = _signInManager.CurrentUserId;

            List<Guid> CurrentuserRoleIds = await unitOfWork.UserRepository.GetQuery()
                .Where(t => t.Id == userId)
                .SelectMany(t => t.Roles.Select(r => r.RoleId))
                .ToListAsync();

            List<string> lstCurrentUserRoleName = await unitOfWork.RoleRepository.GetQuery()
                .Where(a => CurrentuserRoleIds.Contains(a.Id))
                .Select(b => b.Name).ToListAsync();

            var mdEnterprise = await unitOfWork.MDEnterpriseRepository.GetByIdAsync(mdEnterpriseId);

            var typelevel = String.Empty;
            if (mdEnterpriseId == mdEnterpriseGroupId)
            {
                typelevel = Constant.TypeLevelCheckList.Group;
            }
            else if (allMdEnterpriseOpudIds.Contains(mdEnterpriseId))
            {
                typelevel = Constant.TypeLevelCheckList.OPU;
            }
            else
            {
                typelevel = Constant.TypeLevelCheckList.BU;
            }

            var checkRoleUserOpuAdministrator = Petronas.Domain.Helpers.UserHelper.CheckRoleGroupProperty(unitOfWork,
                Constant.UserRole.OPUAdministrator, userId, mdEnterpriseId);

            switch (typelevel)
            {
                case Constant.TypeLevelCheckList.Group:

                    if (!lstCurrentUserRoleName.Contains(Constant.UserRole.UAUCAdministrator) &&
                         !lstCurrentUserRoleName.Contains(Constant.UserRole.SystemAdministrator))
                    {
                        throw new ArgumentException(
                            $"Current user doesn't have permission so this checklist cannot be added or edited! Please try again!");
                    }

                    break;

                case Constant.TypeLevelCheckList.BU:

                    if (!lstCurrentUserRoleName.Contains(Constant.UserRole.BUAdministrator) &&
                         !lstCurrentUserRoleName.Contains(Constant.UserRole.SystemAdministrator))
                    {
                        throw new ArgumentException(
                            $"Current user doesn't have permission so this checklist cannot be added or edited! Please try again!");
                    }

                    break;

                case Constant.TypeLevelCheckList.OPU:

                    if (!checkRoleUserOpuAdministrator &&
                        !lstCurrentUserRoleName.Contains(Constant.UserRole.SystemAdministrator))
                    {
                        throw new ArgumentException(
                            $"Current user doesn't have permission so this checklist cannot be added or edited! Please try again!");
                    }

                    break;

                default:
                    break;
            }

            if (request.Id.HasValue && request.Id != Guid.Empty)
            {

                var checkList = await unitOfWork.MDCheckListRepository.GetByIdAsync(request.Id.Value);

                checkList.Name = request.Name;
                checkList.Description = request.Description;
                checkList.IsActive = request.IsActive.GetValueOrDefault();
                checkList.Type = request.Type;
                checkList.ParentId = request.ParentId;
                checkList.ParentEnterpriseChecklistId = null;
                checkList.TypeLevel = typelevel;
                checkList.SapuraEnergyCategory = request.SapuraEnergyCategory;
                checkList.VelestoCategory = request.VelestoCategory;

                unitOfWork.MDCheckListRepository.Update(checkList);

                //update list child
                var lstCheckListIds = new List<Guid>();
                var childCheckListIds = UaucReportCheckListHelper.GetAllChildCheckList(unitOfWork, lstCheckListIds, checkList.Id);

                foreach (var item in childCheckListIds)
                {
                    var checkListItem = mdCheckLists.FirstOrDefault(c => c.Id == item);
                    if (checkListItem != null)
                    {
                        checkListItem.Description = request.Description;
                        checkListItem.Name = request.Name;
                        checkListItem.IsActive = request.IsActive.GetValueOrDefault();
                        checkListItem.SapuraEnergyCategory = request.SapuraEnergyCategory;
                        checkListItem.VelestoCategory = request.VelestoCategory;

                        checkList.TypeLevel = typelevel;
                        unitOfWork.MDCheckListRepository.Update(checkListItem);
                    }
                }
            }
            else
            {
                var isExisted = await unitOfWork.MDCheckListRepository.GetQuery(true).AnyAsync(x => x.Name == request.Name && x.ParentId == request.ParentId);

                if (isExisted)
                {
                    throw new ArgumentException("The checklist name already exists.");
                }

                var mdEnterpriseSelecteds = unitOfWork.MDEnterpriseRepository.GetQuery(true)
                    .Where(c => mdEnterpriseIds.Contains(c.Id)).ToList();

                var checklistParentName = mdCheckLists.FirstOrDefault(x => x.Id == request.ParentId)?.Name;

                var checklistSameName = mdCheckLists.Where(x => x.Name == checklistParentName).ToList();

                AddChecklist(mdEnterpriseGroupId, allMdEnterpriseOpudIds,
                    mdEnterpriseSelecteds, mdCheckLists, mdEnterpriseId, null, request.ParentId,
                    request, typelevel, checklistSameName);
            }
            //return true;
            return await unitOfWork.SaveChangesAsync() > 0;

        }

        public void AddChecklist(Guid mdEnterpriseGroupId, List<Guid> allMdEnterpriseOpudIds, List<Model.Entities.MDEnterprise> mdEnterpriseSelecteds, IQueryable<Model.Entities.MDCheckList> mdCheckLists,
            Guid mdEnterpriseId, Guid? referenceId, Guid? parentId, CreateUpdateChildCheckListCommand request, string typelevel, List<Model.Entities.MDCheckList> checklistSameName)
        {
            var isCheck = mdCheckLists.Any(x => x.NewMdEnterpriseId == mdEnterpriseId && x.Name == request.Name
                   && x.ParentId == parentId.Value && x.Type == request.Type);

            if (isCheck)
            {
                throw new ArgumentException($"The checklist name with {request.Type} already exists in current OPU or child OPU.");
            }

            var entity = new Model.Entities.MDCheckList
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                Type = request.Type,
                TypeLevel = typelevel,
                IsActive = request.IsActive.GetValueOrDefault(),
                MDEnterpriseId = mdEnterpriseId,
                NewMdEnterpriseId = mdEnterpriseId,
                ParentEnterpriseChecklistId = referenceId,
                ParentId = parentId,
                SapuraEnergyCategory = request.SapuraEnergyCategory,
                VelestoCategory = request.VelestoCategory,
            };
            unitOfWork.MDCheckListRepository.Add(entity);

            var lstId = mdEnterpriseSelecteds.Select(x => x.Id).ToList();

            var exists = checklistSameName.Where(x=> lstId.Contains(x.NewMdEnterpriseId)). ToList();

            foreach (var item in mdEnterpriseSelecteds.Where(c => c.EnterpriseParentId == mdEnterpriseId))
            {

                var parentChecklist = mdCheckLists
                    .Where(c => c.NewMdEnterpriseId == item.Id && c.ParentEnterpriseChecklistId == parentId).FirstOrDefault();

                Guid? newparentId = parentChecklist != null ? parentChecklist.Id : (Guid?)null;

                if (newparentId.HasValue)
                {
                    AddChecklist(mdEnterpriseGroupId, allMdEnterpriseOpudIds,
                           mdEnterpriseSelecteds, mdCheckLists, item.Id, entity.Id, newparentId,
                           request, typelevel, checklistSameName);
                }
                else
                {
                    var parentChecklistId = exists.FirstOrDefault(x => x.NewMdEnterpriseId == item.Id)?.Id;
                    newparentId = parentChecklistId;

                    if(newparentId.HasValue)
                        AddChecklist(mdEnterpriseGroupId, allMdEnterpriseOpudIds,
                               mdEnterpriseSelecteds, mdCheckLists, item.Id, entity.Id, newparentId,
                               request, typelevel, checklistSameName);
                }

            }
        }
    }
}
