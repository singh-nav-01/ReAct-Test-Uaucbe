using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.MDCheckList;
using Petronas.Domain.ViewModel.MasterData.CheckList;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDCheckList
{
    public class ChecklistCloneHandler : BaseHandler, ICommandHandler<ChecklistCloneCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;

        public ChecklistCloneHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public CheckListViewModel Execute(GetByIdCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(ChecklistCloneCommand request)
        {

            var lstEnterprises = await unitOfWork.MDEnterpriseRepository.GetQuery(true).OrderBy(t => t.InsertedAt)
                .Select(t => new
                {
                    t.Id,
                    t.EnterpriseParentId,
                    t.UhseTenantId,
                    t.Name
                }).ToListAsync();

            var lstChecklist = unitOfWork.MDCheckListRepository.GetQuery(true);

            var lstExistedEnterpriseIds = lstChecklist.Select(t => t.NewMdEnterpriseId).Distinct();

            var lstChecklistMapping = await unitOfWork.MDCheckListEnterpriseMapping.GetQuery(true).ToListAsync();

            var lstEnterpriseIds = lstEnterprises.Where(t => t.UhseTenantId == Guid.Empty || t.Name == "PETCO")
                .Select(t => t.Id)
                .Except(lstExistedEnterpriseIds).ToList();

            foreach (var enterpriseId in lstEnterpriseIds)
            {
                var parentEnterpriseId = lstEnterprises.Where(t => t.Id == enterpriseId)
                    .Select(t => t.EnterpriseParentId).FirstOrDefault();

                if (parentEnterpriseId.HasValue)
                {
                    var lstChecklistToAdd = unitOfWork.MDCheckListRepository.GetQuery(true)
                        .Where(t => t.NewMdEnterpriseId == parentEnterpriseId.Value).ToList();

                    // Parent first

                    var lstParents = lstChecklistToAdd.Where(t => !t.ParentId.HasValue).ToList();

                    foreach (var checklistToAdd in lstParents)
                    {
                        var entity = new Model.Entities.MDCheckList
                        {
                            Name = checklistToAdd.Name,
                            ColorCode = checklistToAdd.ColorCode,
                            NewMdEnterpriseId = enterpriseId,
                            Description = checklistToAdd.Description,
                            IsActive = checklistToAdd.IsActive,
                            Id = Guid.NewGuid(),
                            Type = checklistToAdd.Type,
                            InsertedById = Guid.Empty,
                            InsertedAt = DateTime.Now,
                            UpdatedById = Guid.Empty,
                            UpdatedAt = DateTime.Now,
                            TypeLevel = checklistToAdd.TypeLevel,
                            ParentEnterpriseChecklistId = checklistToAdd.Id
                        };
                        unitOfWork.MDCheckListRepository.AddWithoutLog(entity);

                        //Add child checklist
                        var lstChilds = lstChecklistToAdd.Where(t => t.ParentId == checklistToAdd.Id).ToList();

                        foreach (var childClToAdd in lstChilds)
                        {
                            var childEntity = new Model.Entities.MDCheckList
                            {
                                Name = childClToAdd.Name,
                                ColorCode = childClToAdd.ColorCode,
                                NewMdEnterpriseId = enterpriseId,
                                Description = childClToAdd.Description,
                                IsActive = childClToAdd.IsActive,
                                Id = Guid.NewGuid(),
                                Type = childClToAdd.Type,
                                ParentId = entity.Id,
                                InsertedById = Guid.Empty,
                                InsertedAt = DateTime.Now,
                                UpdatedById = Guid.Empty,
                                UpdatedAt = DateTime.Now,
                                TypeLevel = childClToAdd.TypeLevel,
                                ParentEnterpriseChecklistId = childClToAdd.Id
                            };
                            unitOfWork.MDCheckListRepository.AddWithoutLog(childEntity);
                        }
                    }

                    unitOfWork.SaveChangesWithoutDetail();
                }
            }

            // Update referenceId 

            //var lstChecklists = await unitOfWork.MDCheckListRepository.GetQuery(true)
            //    .Where(t => lstEnterpriseIds.Contains(t.NewMdEnterpriseId))
            //    //.Select(t => new
            //    //{
            //    //    t.NewMdEnterpriseId, t.Name, t.Type, t.ParentId
            //    //})
            //    .ToListAsync();

            //foreach (var enterpriseId in lstEnterpriseIds)
            //{
            //    var enterpriseParentId = lstEnterprises.Where(t => t.Id == enterpriseId)
            //        .Select(t => t.EnterpriseParentId).FirstOrDefault();

            //    if (enterpriseParentId.HasValue)
            //    {
            //        var lstChecklistHigher = lstChecklists.Where(t => t.NewMdEnterpriseId == enterpriseParentId.Value)
            //            .ToList();
            //        var lstChecklistCurrent = lstChecklists.Where(t => t.NewMdEnterpriseId == enterpriseId).ToList();

            //        var merge = from h in lstChecklistHigher
            //            from c in lstChecklistCurrent.Where(t => t.Name == h.Name && t.Type == h.Type &&
            //                                                     ((t.ParentId.HasValue && h.ParentId.HasValue) ||
            //                                                      (!t.ParentId.HasValue && !h.ParentId.HasValue)))
            //            select new
            //            {
            //                CurrentChecklistId = c.Id,
            //                HigherChecklistId = h.Id
            //            };

            //        var dictReferenceId = merge.GroupBy(t => t.CurrentChecklistId).Select(t => t.FirstOrDefault())
            //            .ToDictionary(t => t.CurrentChecklistId, t => t.HigherChecklistId);

            //        foreach (var checklist in lstChecklistCurrent)
            //        {
            //            if (dictReferenceId.ContainsKey(checklist.Id))
            //            {
            //                checklist.ParentEnterpriseChecklistId = dictReferenceId[checklist.Id];
            //                unitOfWork.MDCheckListRepository.UpdateWithoutLog(checklist);
            //            }
            //        }

            //        unitOfWork.SaveChangesWithoutDetail();
            //    }

            //}

            return true;

        }
    }
}
