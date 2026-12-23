using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDCheckList;
using Petronas.Domain.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDCheckList
{
    public class UpdateCheckListHandler : BaseHandler, ICommandHandler<CreateUpdateCheckListCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;

        public UpdateCheckListHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public bool Execute(CreateUpdateCheckListCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(CreateUpdateCheckListCommand request)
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
                        throw new ArgumentException(Constant.ErrorFromServer +
                            $"Current user doesn't have permission so this checklist cannot be added or edited! Please try again!");
                    }

                    break;

                case Constant.TypeLevelCheckList.BU:

                    if (!lstCurrentUserRoleName.Contains(Constant.UserRole.BUAdministrator) &&
                         !lstCurrentUserRoleName.Contains(Constant.UserRole.SystemAdministrator))
                    {
                        throw new ArgumentException(Constant.ErrorFromServer +
                            $"Current user doesn't have permission so this checklist cannot be added or edited! Please try again!");
                    }

                    break;

                case Constant.TypeLevelCheckList.OPU:

                    if (!checkRoleUserOpuAdministrator &&
                        !lstCurrentUserRoleName.Contains(Constant.UserRole.SystemAdministrator))
                    {
                        throw new ArgumentException(Constant.ErrorFromServer +
                            $"Current user doesn't have permission so this checklist cannot be added or edited! Please try again!");
                    }

                    break;

                default:
                    break;
            }

            if (request.Id.HasValue && request.Id != Guid.Empty)
            {

                var checkList = await unitOfWork.MDCheckListRepository.GetByIdAsync(request.Id.Value);

                checkList.Description = request.Description;
                checkList.Name = request.CheckList;
                checkList.IsActive = request.IsActive.GetValueOrDefault();
                checkList.Type = request.Type;
                checkList.ColorCode = request.ColorCode;
                checkList.ParentEnterpriseChecklistId = null;
                checkList.TypeLevel = typelevel;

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
                        checkListItem.Name = request.CheckList;
                        checkListItem.IsActive = request.IsActive.GetValueOrDefault();
                        checkListItem.TypeLevel = typelevel;
                        unitOfWork.MDCheckListRepository.Update(checkListItem);
                    }
                }
            }
            else
            {
                var isExisted = await unitOfWork.MDCheckListRepository.GetQuery(true)
                    .AnyAsync(x => x.Name == request.CheckList && x.Type == request.Type && x.ParentId == null && x.NewMdEnterpriseId == mdEnterpriseId);

                if (isExisted)
                {
                    throw new ArgumentException(Constant.ErrorFromServer + $"The checklist name already exists.");
                }


                var mdEnterpriseSelecteds = unitOfWork.MDEnterpriseRepository.GetQuery(true)
                    .Where(c => mdEnterpriseIds.Contains(c.Id)).ToList();

                var mdEnterpriseExisted = unitOfWork.MDCheckListRepository.GetQuery(true)
                        .Where(c => c.Name == request.CheckList && c.ParentId == null && c.Type == request.Type)
                        .Select(c => new EnterpriseModel
                        {
                            NewMdEnterpriseId = c.NewMdEnterpriseId,
                            Type = c.Type
                        })
                        .ToList();


                AddChecklist(mdEnterpriseGroupId, allMdEnterpriseOpudIds,
                    mdEnterpriseSelecteds, mdEnterpriseExisted, mdEnterpriseId, null,
                    request, typelevel);
            }

            return await unitOfWork.SaveChangesAsync() > 0;
        }

        public void AddChecklist(Guid mdEnterpriseGroupId, List<Guid> allMdEnterpriseOpudIds, List<Model.Entities.MDEnterprise> mdEnterpriseSelecteds, List<EnterpriseModel> mdEnterpriseExisted, Guid mdEnterpriseId, Guid? referenceId, CreateUpdateCheckListCommand request, string typelevel)
        {
            var globalEnterprise = GlobalStaticCache.ListEnterprises;

            var isCheck = mdEnterpriseExisted.Any(x => x.NewMdEnterpriseId == mdEnterpriseId && x.Type == request.Type);
            if (isCheck)
            {
                var lstEnteprise = globalEnterprise.Where(x => x.Id == mdEnterpriseId).Select(x => x.Name).ToList();
                var opuNames = string.Empty;

                if (lstEnteprise.Any())
                    opuNames = string.Join(", ", lstEnteprise);
                throw new ArgumentException(Constant.ErrorFromServer + $"The checklist name with {request.Type} already exists in current or child OPU({opuNames}).");
            }
            var entity = new Model.Entities.MDCheckList
            {
                Id = Guid.NewGuid(),
                Name = request.CheckList,
                Description = request.Description,
                Type = request.Type,
                TypeLevel = typelevel,
                IsActive = request.IsActive.GetValueOrDefault(),
                MDEnterpriseId = mdEnterpriseId,
                NewMdEnterpriseId = mdEnterpriseId,
                ParentEnterpriseChecklistId = referenceId,
                ColorCode = request.ColorCode,
            };
            unitOfWork.MDCheckListRepository.Add(entity);

            foreach (var item in mdEnterpriseSelecteds.Where(c => c.EnterpriseParentId == mdEnterpriseId))
            {

                AddChecklist(mdEnterpriseGroupId, allMdEnterpriseOpudIds,
                    mdEnterpriseSelecteds, mdEnterpriseExisted, item.Id, entity.Id,
                    request, typelevel);
            }
        }
    }
}

public class EnterpriseModel
{
    public string Type { get; set; }
    public Guid NewMdEnterpriseId { get; set; }
}