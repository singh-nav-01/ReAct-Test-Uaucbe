using IP.Products.Model.UAUCIntegration;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.ViewModel.MasterData.CheckList;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Helpers
{
    public static class UaucReportCheckListHelper
    {
        public static async Task CreateUpdateUAUCReportCheckList(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager,
            IQueryable<MDCheckList> query, Guid? mdEnterpriseId,
            Guid uaucReportId, List<UAUCReportCheckListIntegrationModel> lstChecklistInsert)
        {
            if (lstChecklistInsert != null)
            {
                var lstCheckListByEnterprise = await GetCheckListByEnterprise(unitOfWork, signInManager, query, mdEnterpriseId, true);
                var checkListIds = lstCheckListByEnterprise.Select(c => c.Id).ToList();
                var checklistInsertIds = lstChecklistInsert.Select(l => l.CheckListId);
                var checklistIds = await unitOfWork.MDCheckListRepository.GetQuery(t => checkListIds.Contains(t.Id) && checklistInsertIds.Contains(t.Id))
                    .Select(t => t.Id).ToListAsync();
                var lstCheckListHandle = lstChecklistInsert.Where(d => checklistIds.Contains(d.CheckListId)).ToList();
                await CreateUpdateUAUCReportCheckListIntegration(unitOfWork, uaucReportId, lstCheckListHandle);
            }
        }

        public static async Task CreateUpdateUAUCReportCheckList(IPetronasUnitOfWork unitOfWork, Guid uaucReportId, List<Guid> checkListIds)
        {
            if (checkListIds == null)
            {
                checkListIds = new List<Guid>();
            }
            var existedCheckListofCurrentReport =
               await unitOfWork.UAUCReportChecklistRepository.GetQuery()
                    .Where(x => !x.IsDeleted && x.UAUCReportId == uaucReportId).ToListAsync();

            var uaucReportItem = await unitOfWork.UAUCReportRepository.GetByIdAsync(uaucReportId);

            var dicParentChecklist = unitOfWork.MDCheckListRepository.GetQuery(d => checkListIds.Contains(d.Id))
                    .Select(d => new
                    {
                        Id = d.Id,
                        ParentId = d.ParentId
                    })
                    .ToList();
            // Date: 2020-09-10 - Add more object store list parentChecklistIds
            var parentChecklistIds = new List<Guid>();

            // If doesnt exist any item for current Near Miss Report (Near Miss Report has just created)
            if (!existedCheckListofCurrentReport.Any())
            {
                foreach (var checkListId in checkListIds)
                {
                    var newEntity = new Petronas.Model.Entities.UAUCReportChecklist
                    {
                        Id = Guid.NewGuid(),
                        UAUCReportId = uaucReportId,
                        UAUCReport = uaucReportItem,
                        ChecklistId = checkListId
                    };

                    // Update ParemtId for UAUC Insight
                    var findItem = dicParentChecklist.FirstOrDefault(d => d.Id == checkListId);
                    if (findItem != null)
                    {
                        if (findItem.ParentId != null)
                            newEntity.ParentChecklistId = findItem.ParentId;
                        else
                            newEntity.ParentChecklistId = findItem.Id;

                        if (newEntity.ParentChecklistId != null && !parentChecklistIds.Contains(newEntity.ParentChecklistId.Value))
                            parentChecklistIds.Add(newEntity.ParentChecklistId.Value);
                    }

                    unitOfWork.UAUCReportChecklistRepository.Add(newEntity);
                }
            }
            else
            {
                // get list of all new Item (item that exist in command but not in list get from DB)
                var listNewItem =
                    checkListIds.Where(x => existedCheckListofCurrentReport.All(t => t.ChecklistId != x));

                // get list of all Delete Item (item that not exist in command but present in list get from DB)
                var listDeleteItem =
                    existedCheckListofCurrentReport.Where(x => checkListIds.All(t => t != x.ChecklistId));

                // Start Create new item
                foreach (var newEntity in listNewItem
                    .Select(item => new Petronas.Model.Entities.UAUCReportChecklist
                    {
                        Id = Guid.NewGuid(),
                        UAUCReport = uaucReportItem,
                        UAUCReportId = uaucReportId,
                        ChecklistId = item
                    }))
                {
                    // Update ParemtId for UAUC Insight
                    var findItem = dicParentChecklist.FirstOrDefault(d => d.Id == newEntity.ChecklistId);
                    if (findItem != null)
                    {
                        if (findItem.ParentId != null)
                            newEntity.ParentChecklistId = findItem.ParentId;

                        else
                            newEntity.ParentChecklistId = findItem.Id;

                        if (newEntity.ParentChecklistId != null && !parentChecklistIds.Contains(newEntity.ParentChecklistId.Value))
                            parentChecklistIds.Add(newEntity.ParentChecklistId.Value);
                    }

                    unitOfWork.UAUCReportChecklistRepository.Add(newEntity);
                }

                // Delete all item in listDeleteItem
                foreach (var item in listDeleteItem)
                {
                    item.IsDeleted = true;

                    unitOfWork.UAUCReportChecklistRepository.Update(item);
                }

                // For others item that not effected, we change nothing.
            }

            // Date: 2020-09-10 - Add more object store list parentChecklistIds
            var parentChecklistNames = unitOfWork.MDCheckListRepository.GetQuery(d => parentChecklistIds.Contains(d.Id)).Select(x => x.Name).ToList();
            if (parentChecklistNames.Any())
                uaucReportItem.ParentChecklistNames = ";" + string.Join(";", parentChecklistNames) + ";";
            else
                uaucReportItem.ParentChecklistNames = null;
        }


        public static async Task CreateUpdateUAUCReportCheckListWithRemark(IPetronasUnitOfWork unitOfWork, Guid uaucReportId, List<CheckListWithRemarkCommand> checkListWithRemarks)
        {
            if (checkListWithRemarks == null && !checkListWithRemarks.Any())
            {
                checkListWithRemarks = new List<CheckListWithRemarkCommand>();
            }
            var existedCheckListofCurrentReport =
               await unitOfWork.UAUCReportChecklistRepository.GetQuery()
                    .Where(x => !x.IsDeleted && x.UAUCReportId == uaucReportId).ToListAsync();

            var uaucReportItem = await unitOfWork.UAUCReportRepository.GetByIdAsync(uaucReportId);

            var checkListIds = checkListWithRemarks.Select(c => c.Id).ToList();

            var dicParentChecklist = unitOfWork.MDCheckListRepository.GetQuery(d => checkListIds.Contains(d.Id))
                    .Select(d => new
                    {
                        Id = d.Id,
                        ParentId = d.ParentId
                    })
                    .ToList();

            // If doesnt exist any item for current Near Miss Report (Near Miss Report has just created)
            if (!existedCheckListofCurrentReport.Any())
            {
                foreach (var checkListWithRemark in checkListWithRemarks)
                {
                    var newEntity = new Petronas.Model.Entities.UAUCReportChecklist
                    {
                        Id = Guid.NewGuid(),
                        UAUCReportId = uaucReportId,
                        UAUCReport = uaucReportItem,
                        ChecklistId = checkListWithRemark.Id,
                        Remark = checkListWithRemark.RemarkOthersCheckList
                    };

                    // Update ParemtId for UAUC Insight
                    var findItem = dicParentChecklist.FirstOrDefault(d => d.Id == checkListWithRemark.Id);
                    if (findItem != null)
                    {
                        if (findItem.ParentId != null)
                            newEntity.ParentChecklistId = findItem.ParentId;
                        else
                            newEntity.ParentChecklistId = findItem.Id;
                    }

                    unitOfWork.UAUCReportChecklistRepository.Add(newEntity);
                }
            }
            else
            {
                // get list of all new Item (item that exist in command but not in list get from DB)
                var listNewItem =
                    checkListIds.Where(x => existedCheckListofCurrentReport.All(t => t.ChecklistId != x));

                // get list of all Delete Item (item that not exist in command but present in list get from DB)
                var listDeleteItem =
                    existedCheckListofCurrentReport.Where(x => checkListIds.All(t => t != x.ChecklistId));

                // Start Create new item
                foreach (var newEntity in listNewItem
                    .Select(item => new Petronas.Model.Entities.UAUCReportChecklist
                    {
                        Id = Guid.NewGuid(),
                        UAUCReport = uaucReportItem,
                        UAUCReportId = uaucReportId,
                        ChecklistId = item,
                        Remark = checkListWithRemarks.FirstOrDefault(c => c.Id == item).RemarkOthersCheckList
                    }))
                {
                    // Update ParemtId for UAUC Insight
                    var findItem = dicParentChecklist.FirstOrDefault(d => d.Id == newEntity.ChecklistId);
                    if (findItem != null)
                    {
                        if (findItem.ParentId != null)
                            newEntity.ParentChecklistId = findItem.ParentId;
                        else
                            newEntity.ParentChecklistId = findItem.Id;
                    }

                    unitOfWork.UAUCReportChecklistRepository.Add(newEntity);
                }

                //Update Remark
                foreach (var item in existedCheckListofCurrentReport)
                {
                    var checklistInList = checkListWithRemarks.FirstOrDefault(c => c.Id == item.ChecklistId);
                    if (checklistInList != null)
                    {
                        item.Remark = checklistInList.RemarkOthersCheckList;

                        unitOfWork.UAUCReportChecklistRepository.Update(item);
                    }
                }

                // Delete all item in listDeleteItem
                foreach (var item in listDeleteItem)
                {
                    item.IsDeleted = true;

                    unitOfWork.UAUCReportChecklistRepository.Update(item);
                }

                // For others item that not effected, we change nothing.
            }

        }



        public static async Task CreateUpdateUAUCReportCheckListIntegration(IPetronasUnitOfWork unitOfWork, Guid uaucReportId, List<UAUCReportCheckListIntegrationModel> lstCheckListIntegration)
        {
            if (lstCheckListIntegration == null && !lstCheckListIntegration.Any())
            {
                lstCheckListIntegration = new List<UAUCReportCheckListIntegrationModel>();
            }
            var existedCheckListofCurrentReport =
               await unitOfWork.UAUCReportChecklistRepository.GetQuery()
                    .Where(x => !x.IsDeleted && x.UAUCReportId == uaucReportId).ToListAsync();

            var uaucReportItem = await unitOfWork.UAUCReportRepository.GetByIdAsync(uaucReportId);

            var checkListIds = lstCheckListIntegration.Select(c => c.CheckListId).ToList();

            var dicParentChecklist = unitOfWork.MDCheckListRepository.GetQuery(d => checkListIds.Contains(d.Id))
                    .Select(d => new
                    {
                        Id = d.Id,
                        ParentId = d.ParentId
                    })
                    .ToList();

            // If doesnt exist any item for current Near Miss Report (Near Miss Report has just created)
            if (!existedCheckListofCurrentReport.Any())
            {
                foreach (var checkListIntegration in lstCheckListIntegration)
                {
                    var newEntity = new Petronas.Model.Entities.UAUCReportChecklist
                    {
                        Id = Guid.NewGuid(),
                        UAUCReportId = uaucReportId,
                        UAUCReport = uaucReportItem,
                        ChecklistId = checkListIntegration.CheckListId,
                        Remark = checkListIntegration.Remark
                    };

                    // Update ParemtId for UAUC Insight
                    var findItem = dicParentChecklist.FirstOrDefault(d => d.Id == checkListIntegration.CheckListId);
                    if (findItem != null)
                    {
                        if (findItem.ParentId != null)
                            newEntity.ParentChecklistId = findItem.ParentId;
                        else
                            newEntity.ParentChecklistId = findItem.Id;
                    }

                    unitOfWork.UAUCReportChecklistRepository.Add(newEntity);
                }
            }
            else
            {
                // get list of all new Item (item that exist in command but not in list get from DB)
                var listNewItem =
                    checkListIds.Where(x => existedCheckListofCurrentReport.All(t => t.ChecklistId != x));

                // get list of all Delete Item (item that not exist in command but present in list get from DB)
                var listDeleteItem =
                    existedCheckListofCurrentReport.Where(x => checkListIds.All(t => t != x.ChecklistId));

                // Start Create new item
                foreach (var newEntity in listNewItem
                    .Select(item => new Petronas.Model.Entities.UAUCReportChecklist
                    {
                        Id = Guid.NewGuid(),
                        UAUCReport = uaucReportItem,
                        UAUCReportId = uaucReportId,
                        ChecklistId = item,
                        Remark = lstCheckListIntegration.FirstOrDefault(c => c.CheckListId == item).Remark
                    }))
                {
                    // Update ParemtId for UAUC Insight
                    var findItem = dicParentChecklist.FirstOrDefault(d => d.Id == newEntity.ChecklistId);
                    if (findItem != null)
                    {
                        if (findItem.ParentId != null)
                            newEntity.ParentChecklistId = findItem.ParentId;
                        else
                            newEntity.ParentChecklistId = findItem.Id;
                    }

                    unitOfWork.UAUCReportChecklistRepository.Add(newEntity);
                }

                //Update Remark
                foreach (var item in existedCheckListofCurrentReport)
                {
                    var checklistInList = lstCheckListIntegration.Where(c => c.CheckListId == item.ChecklistId).FirstOrDefault();
                    if (checklistInList != null)
                    {
                        item.Remark = checklistInList.Remark;

                        unitOfWork.UAUCReportChecklistRepository.Update(item);
                    }

                }

                // Delete all item in listDeleteItem
                foreach (var item in listDeleteItem)
                {
                    item.IsDeleted = true;

                    unitOfWork.UAUCReportChecklistRepository.Update(item);
                }

                // For others item that not effected, we change nothing.
            }

        }

        public static async Task<List<CheckListViewModel>> GetCheckListByEnterprise(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager, IQueryable<MDCheckList> query, Guid? mdEnterpriseId, bool isShowInactive = false, List<Guid> mdEnterprisePdtIds = null)
        {
            var lstMasterChecklist = new List<CheckListViewModel>();

            var currentOpuId = mdEnterpriseId.HasValue ? mdEnterpriseId.Value : signInManager.ListSelectedOpuIds.FirstOrDefault();

            var checkEnterpriseAisc = unitOfWork.MDEnterpriseRepository.GetQuery()
               .Any(x => x.Id == currentOpuId && x.EnterpriseByTypeMenu.ToLower().Contains(Constant.EnterpriseTypeMenu.AiscMenu.ToLower()));

            if (!isShowInactive)
            {
                query = query.Where(c => c.IsActive);
            }

            if (!checkEnterpriseAisc)
            {
                query = query.Where(x => x.Name.ToLower() != Constant.AISC.AiscCategory.ToLower());
            }

            if (mdEnterprisePdtIds != null && mdEnterprisePdtIds.Any())
            {
                query = query.Where(c => c.NewMdEnterpriseId == currentOpuId || mdEnterprisePdtIds.Contains(c.NewMdEnterpriseId));
            }
            else
            {
                query = query.Where(t => t.NewMdEnterpriseId == currentOpuId);
            }

            lstMasterChecklist =
                   await query.Select(m =>
                       new CheckListViewModel
                       {
                           Id = m.Id,
                           CheckList = m.Name,
                           Type = m.Type,
                           TypeLevel = m.TypeLevel,
                           Description = m.Description,
                           UpdatedAt = m.UpdatedAt,
                           UpdatedBy = m.UpdatedBy.DisplayName,
                           IsActive = m.IsActive,
                           ParentId = m.ParentId,
                           ColorCode = m.ColorCode,
                           ParentName = m.Parent.Name
                       }).OrderBy(c => c.CheckList).ToListAsync();

            return lstMasterChecklist;

            //var lstMasterChecklist = new List<CheckListViewModel>();

            //var currentOpuId = mdEnterpriseId.HasValue ? mdEnterpriseId.Value : signInManager.ListSelectedOpuIds.FirstOrDefault();

            //var opu = await unitOfWork.MDEnterpriseRepository.GetByIdAsync(currentOpuId);
            //var currentOpu = opu;
            //string petcoEnterprise = string.IsNullOrEmpty(Convert.ToString(ConfigurationManager.AppSettings["EnterprisePETCO"])) ? "PETCO" : Convert.ToString(ConfigurationManager.AppSettings["EnterprisePETCO"]);

            //if (opu != null)
            //{
            //    var lstOpuIds = new List<Guid>()
            //    {
            //        opu.Id
            //    };


            //    //get list OPU Id
            //    while (true)
            //    {
            //        if (opu.EnterpriseParentId.HasValue)
            //        {
            //            lstOpuIds.Add(opu.EnterpriseParentId.Value);
            //            opu = opu.EnterpriseParent;
            //        }
            //        else
            //        {
            //            break;
            //        }
            //    }

            //    if (currentOpu.Name == petcoEnterprise)
            //    {
            //        lstOpuIds.Remove(currentOpu.Id);
            //    }

            //    var lstChecklistMapping = await unitOfWork.MDCheckListEnterpriseMapping
            //        .GetQuery(t => t.MDEnterpriseId.HasValue && lstOpuIds.Contains(t.MDEnterpriseId.Value)).Select(t =>
            //            new
            //            {
            //                t.Action,
            //                t.Name,
            //                t.MDEnterpriseId,
            //                t.CheckListId,
            //                t.InsertedAt
            //            }).ToListAsync();

            //    lstOpuIds.Reverse();
            //    var groupOpuId = lstOpuIds.FirstOrDefault();

            //    lstMasterChecklist =
            //        await query.Where(t => groupOpuId == t.MDEnterpriseId).Select(m =>
            //            new CheckListViewModel
            //            {
            //                Id = m.Id,
            //                CheckList = m.Name,
            //                Type = m.Type,
            //                TypeLevel = m.TypeLevel,
            //                Description = m.Description,
            //                UpdatedAt = m.UpdatedAt,
            //                UpdatedBy = m.UpdatedBy.DisplayName,
            //                IsActive = m.IsActive,
            //                ParentId = m.ParentId,
            //                ColorCode = m.ColorCode,
            //                ParentName = m.Parent.Name
            //            }).ToListAsync();

            //    // resolve Checklist by Enterprise

            //    foreach (var opuId in lstOpuIds.Where(t => t != groupOpuId))
            //    {
            //        foreach (var mapping in lstChecklistMapping.Where(t => t.MDEnterpriseId == opuId)
            //            .OrderBy(t => t.InsertedAt))
            //        {
            //            switch (mapping.Action)
            //            {
            //                case Constant.ChecklistMappingAction.Add:
            //                    {
            //                        if (mapping.CheckListId.HasValue)
            //                        {
            //                            var checklist = await query
            //                                .Where(t => t.Id == mapping.CheckListId.Value).Select(m =>
            //                                    new CheckListViewModel
            //                                    {
            //                                        Id = m.Id,
            //                                        CheckList = m.Name,
            //                                        Type = m.Type,
            //                                        TypeLevel = m.TypeLevel,
            //                                        Description = m.Description,
            //                                        UpdatedAt = m.UpdatedAt,
            //                                        UpdatedBy = m.UpdatedBy.DisplayName,
            //                                        IsActive = m.IsActive,
            //                                        ParentId = m.ParentId,
            //                                        ParentName = m.Parent.Name

            //                                    }).FirstOrDefaultAsync();
            //                            if (checklist != null)
            //                            {
            //                                lstMasterChecklist.Add(checklist);
            //                            }
            //                        }

            //                        break;
            //                    }

            //                case Constant.ChecklistMappingAction.Update:
            //                    {
            //                        if (mapping.CheckListId.HasValue)
            //                        {
            //                            var checklist =
            //                                lstMasterChecklist.FirstOrDefault(t => t.Id == mapping.CheckListId.Value);
            //                            if (checklist != null)
            //                            {
            //                                checklist.CheckList = mapping.Name;
            //                                checklist.IsActive = true;
            //                            }

            //                            else if (checklist == null && !isShowInactive)
            //                            {
            //                                var checklistagain = await query
            //                                    .Where(t => t.Id == mapping.CheckListId.Value).Select(m =>
            //                                        new CheckListViewModel
            //                                        {
            //                                            Id = m.Id,
            //                                            CheckList = m.Name,
            //                                            Type = m.Type,
            //                                            TypeLevel = m.TypeLevel,
            //                                            Description = m.Description,
            //                                            UpdatedAt = m.UpdatedAt,
            //                                            UpdatedBy = m.UpdatedBy != null ? m.UpdatedBy.DisplayName : string.Empty,
            //                                            IsActive = m.IsActive,
            //                                            ParentId = m.ParentId,
            //                                            ParentName = m.Parent.Name

            //                                        }).FirstOrDefaultAsync();

            //                                if (checklistagain != null)
            //                                {
            //                                    lstMasterChecklist.Add(checklistagain);
            //                                }
            //                            }

            //                        }

            //                        break;
            //                    }

            //                case Constant.ChecklistMappingAction.Inactive:
            //                    {

            //                        if (mapping.CheckListId.HasValue)
            //                        {
            //                            var checklist =
            //                                lstMasterChecklist.FirstOrDefault(
            //                                    t => t.Id == mapping.CheckListId.Value);
            //                            if (checklist != null)
            //                            {
            //                                if (isShowInactive)
            //                                {
            //                                    if (!string.IsNullOrEmpty(mapping.Name))
            //                                    {
            //                                        checklist.CheckList = mapping.Name;
            //                                    }

            //                                    checklist.IsActive = false;
            //                                }
            //                                else
            //                                {
            //                                    lstMasterChecklist.Remove(checklist);
            //                                }
            //                            }
            //                        }


            //                        break;
            //                    }
            //            }
            //        }
            //    }
            //}

            //if (currentOpu.Name == petcoEnterprise)
            //{
            //    var lstChecklistMappingPetco = await unitOfWork.MDCheckListEnterpriseMapping
            //     .GetQuery(t => t.MDEnterpriseId.HasValue && t.MDEnterpriseId.Value == currentOpu.Id).Select(t =>
            //         new
            //         {
            //             t.Action,
            //             t.Name,
            //             t.MDEnterpriseId,
            //             t.CheckListId,
            //             t.InsertedAt
            //         }).ToListAsync();

            //    var lstMasterChecklistPETCO =
            //       await query.Where(t => t.MDEnterpriseId == currentOpu.Id).Select(m =>
            //             new CheckListViewModel
            //             {
            //                 Id = m.Id,
            //                 CheckList = m.Name,
            //                 Type = m.Type,
            //                 TypeLevel = m.TypeLevel,
            //                 Description = m.Description,
            //                 UpdatedAt = m.UpdatedAt,
            //                 UpdatedBy = m.UpdatedBy.DisplayName,
            //                 IsActive = m.IsActive,
            //                 ParentId = m.ParentId,
            //                 ColorCode = m.ColorCode,
            //                 ParentName = m.Parent.Name
            //             }).ToListAsync();

            //    foreach (var mapping in lstChecklistMappingPetco.OrderBy(t => t.InsertedAt))
            //    {
            //        switch (mapping.Action)
            //        {
            //            case Constant.ChecklistMappingAction.Add:
            //                {
            //                    if (mapping.CheckListId.HasValue)
            //                    {
            //                        var checklist = await query
            //                            .Where(t => t.Id == mapping.CheckListId.Value).Select(m =>
            //                                new CheckListViewModel
            //                                {
            //                                    Id = m.Id,
            //                                    CheckList = m.Name,
            //                                    Type = m.Type,
            //                                    TypeLevel = m.TypeLevel,
            //                                    Description = m.Description,
            //                                    UpdatedAt = m.UpdatedAt,
            //                                    UpdatedBy = m.UpdatedBy.DisplayName,
            //                                    IsActive = m.IsActive,
            //                                    ParentId = m.ParentId,
            //                                    ParentName = m.Parent.Name

            //                                }).FirstOrDefaultAsync();
            //                        if (checklist != null)
            //                        {
            //                            lstMasterChecklistPETCO.Add(checklist);
            //                        }
            //                    }

            //                    break;
            //                }

            //            case Constant.ChecklistMappingAction.Update:
            //                {
            //                    if (mapping.CheckListId.HasValue)
            //                    {
            //                        var checklist =
            //                            lstMasterChecklistPETCO.FirstOrDefault(t => t.Id == mapping.CheckListId.Value);
            //                        if (checklist != null)
            //                        {
            //                            checklist.CheckList = mapping.Name;
            //                            checklist.IsActive = true;
            //                        }

            //                        else if (checklist == null && !isShowInactive)
            //                        {
            //                            var checklistagain = await query
            //                                .Where(t => t.Id == mapping.CheckListId.Value).Select(m =>
            //                                    new CheckListViewModel
            //                                    {
            //                                        Id = m.Id,
            //                                        CheckList = m.Name,
            //                                        Type = m.Type,
            //                                        TypeLevel = m.TypeLevel,
            //                                        Description = m.Description,
            //                                        UpdatedAt = m.UpdatedAt,
            //                                        UpdatedBy = m.UpdatedBy != null ? m.UpdatedBy.DisplayName : string.Empty,
            //                                        IsActive = m.IsActive,
            //                                        ParentId = m.ParentId,
            //                                        ParentName = m.Parent.Name

            //                                    }).FirstOrDefaultAsync();

            //                            if (checklistagain != null)
            //                            {
            //                                lstMasterChecklistPETCO.Add(checklistagain);
            //                            }
            //                        }

            //                    }

            //                    break;
            //                }

            //            case Constant.ChecklistMappingAction.Inactive:
            //                {

            //                    if (mapping.CheckListId.HasValue)
            //                    {
            //                        var checklist =
            //                            lstMasterChecklistPETCO.FirstOrDefault(
            //                                t => t.Id == mapping.CheckListId.Value);
            //                        if (checklist != null)
            //                        {
            //                            if (isShowInactive)
            //                            {
            //                                if (!string.IsNullOrEmpty(mapping.Name))
            //                                {
            //                                    checklist.CheckList = mapping.Name;
            //                                }

            //                                checklist.IsActive = false;
            //                            }
            //                            else
            //                            {
            //                                lstMasterChecklistPETCO.Remove(checklist);
            //                            }
            //                        }
            //                    }


            //                    break;
            //                }
            //        }
            //    }

            //    lstMasterChecklist.AddRange(lstMasterChecklistPETCO);
            //}
            //return lstMasterChecklist;
        }


        public static List<Guid> GetAllChildCheckList(IPetronasUnitOfWork unitOfWork, List<Guid> lstCheckListIds,
            Guid parentId)
        {

            var lstChildQuery = unitOfWork.MDCheckListRepository.GetQuery(true)
                .Where(l => l.ParentEnterpriseChecklistId.HasValue && l.ParentEnterpriseChecklistId == parentId)
                .Select(t => t.Id);

            var lstChildIds = lstChildQuery.ToList();


            if (lstChildIds.Any())
            {
                foreach (var child in lstChildIds)
                {
                    lstCheckListIds.Add(child);
                    parentId = child;
                    GetAllChildCheckList(unitOfWork, lstCheckListIds, child);
                }
            }

            return lstCheckListIds;

        }

        public static List<MDCheckList> GetAllChildCheckList(IPetronasUnitOfWork unitOfWork,
            List<Guid> lstChildEnterpriseIds,
            MDCheckList checkList)
        {
            lstChildEnterpriseIds = lstChildEnterpriseIds.Where(t => t != checkList.NewMdEnterpriseId).ToList();
            var results = unitOfWork.MDCheckListRepository.GetQuery(true)
                .Where(t => lstChildEnterpriseIds.Contains(t.NewMdEnterpriseId) && t.Name == checkList.Name &&
                            t.Type == checkList.Type && t.TypeLevel == checkList.TypeLevel)
                .ToList();

            return results;

        }


        public static async Task<List<CheckListViewModel>> GetCheckListByEnterprise(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager, List<MDCheckList> query, Guid? mdEnterpriseId, List<MDCheckListEnterpriseMapping> lstMappings, bool isShowInactive = false)
        {
            var lstMasterChecklist = new List<CheckListViewModel>();

            var currentOpuId = mdEnterpriseId.HasValue ? mdEnterpriseId.Value : signInManager.ListSelectedOpuIds.FirstOrDefault();

            var opu = await unitOfWork.MDEnterpriseRepository.GetByIdAsync(currentOpuId);
            var currentOpu = opu;
            string petcoEnterprise = string.IsNullOrEmpty(Convert.ToString(ConfigurationManager.AppSettings["EnterprisePETCO"])) ? "PETCO" : Convert.ToString(ConfigurationManager.AppSettings["EnterprisePETCO"]);

            if (opu != null)
            {
                var lstOpuIds = new List<Guid>()
                {
                    opu.Id
                };


                //get list OPU Id
                while (true)
                {
                    if (opu.EnterpriseParentId.HasValue)
                    {
                        lstOpuIds.Add(opu.EnterpriseParentId.Value);
                        opu = opu.EnterpriseParent;
                    }
                    else
                    {
                        break;
                    }
                }

                if (currentOpu.Name == petcoEnterprise)
                {
                    lstOpuIds.Remove(currentOpu.Id);
                }

                var lstChecklistMapping = lstMappings
                    .Where(t => t.MDEnterpriseId.HasValue && lstOpuIds.Contains(t.MDEnterpriseId.Value)).Select(t =>
                        new
                        {
                            t.Action,
                            t.Name,
                            t.MDEnterpriseId,
                            t.CheckListId,
                            t.InsertedAt
                        }).ToList();

                lstOpuIds.Reverse();
                var groupOpuId = lstOpuIds.FirstOrDefault();

                lstMasterChecklist =
                    query.Where(t => groupOpuId == t.MDEnterpriseId).Select(m =>
                        new CheckListViewModel
                        {
                            Id = m.Id,
                            CheckList = m.Name,
                            Type = m.Type,
                            TypeLevel = m.TypeLevel,
                            Description = m.Description,
                            UpdatedAt = m.UpdatedAt,
                            UpdatedBy = m.UpdatedBy.DisplayName,
                            IsActive = m.IsActive,
                            ParentId = m.ParentId,
                            ColorCode = m.ColorCode,
                        }).ToList();

                // resolve Checklist by Enterprise

                foreach (var opuId in lstOpuIds.Where(t => t != groupOpuId))
                {
                    foreach (var mapping in lstChecklistMapping.Where(t => t.MDEnterpriseId == opuId)
                        .OrderBy(t => t.InsertedAt))
                    {
                        switch (mapping.Action)
                        {
                            case Constant.ChecklistMappingAction.Add:
                                {
                                    if (mapping.CheckListId.HasValue)
                                    {
                                        var checklist = query
                                            .Where(t => t.Id == mapping.CheckListId.Value).Select(m =>
                                                new CheckListViewModel
                                                {
                                                    Id = m.Id,
                                                    CheckList = m.Name,
                                                    Type = m.Type,
                                                    TypeLevel = m.TypeLevel,
                                                    Description = m.Description,
                                                    UpdatedAt = m.UpdatedAt,
                                                    UpdatedBy = m.UpdatedBy.DisplayName,
                                                    IsActive = m.IsActive,
                                                    ParentId = m.ParentId,

                                                }).FirstOrDefault();
                                        if (checklist != null)
                                        {
                                            lstMasterChecklist.Add(checklist);
                                        }
                                    }

                                    break;
                                }

                            case Constant.ChecklistMappingAction.Update:
                                {
                                    if (mapping.CheckListId.HasValue)
                                    {
                                        var checklist =
                                            lstMasterChecklist.FirstOrDefault(t => t.Id == mapping.CheckListId.Value);
                                        if (checklist != null)
                                        {
                                            checklist.CheckList = mapping.Name;
                                            checklist.IsActive = true;
                                        }

                                        else if (checklist == null && !isShowInactive)
                                        {
                                            var checklistagain = query
                                                .Where(t => t.Id == mapping.CheckListId.Value).Select(m =>
                                                    new CheckListViewModel
                                                    {
                                                        Id = m.Id,
                                                        CheckList = m.Name,
                                                        Type = m.Type,
                                                        TypeLevel = m.TypeLevel,
                                                        Description = m.Description,
                                                        UpdatedAt = m.UpdatedAt,
                                                        UpdatedBy = m.UpdatedBy != null ? m.UpdatedBy.DisplayName : string.Empty,
                                                        IsActive = m.IsActive,
                                                        ParentId = m.ParentId,

                                                    }).FirstOrDefault();

                                            if (checklistagain != null)
                                            {
                                                lstMasterChecklist.Add(checklistagain);
                                            }
                                        }

                                    }

                                    break;
                                }

                            case Constant.ChecklistMappingAction.Inactive:
                                {

                                    if (mapping.CheckListId.HasValue)
                                    {
                                        var checklist =
                                            lstMasterChecklist.FirstOrDefault(
                                                t => t.Id == mapping.CheckListId.Value);
                                        if (checklist != null)
                                        {
                                            if (isShowInactive)
                                            {
                                                if (!string.IsNullOrEmpty(mapping.Name))
                                                {
                                                    checklist.CheckList = mapping.Name;
                                                }

                                                checklist.IsActive = false;
                                            }
                                            else
                                            {
                                                lstMasterChecklist.Remove(checklist);
                                            }
                                        }
                                    }


                                    break;
                                }
                        }
                    }
                }
            }

            if (currentOpu.Name == petcoEnterprise)
            {
                var lstChecklistMappingPetco = await unitOfWork.MDCheckListEnterpriseMapping
                 .GetQuery(t => t.MDEnterpriseId.HasValue && t.MDEnterpriseId.Value == currentOpu.Id).Select(t =>
                     new
                     {
                         t.Action,
                         t.Name,
                         t.MDEnterpriseId,
                         t.CheckListId,
                         t.InsertedAt
                     }).ToListAsync();

                var lstMasterChecklistPETCO =
                   query.Where(t => t.MDEnterpriseId == currentOpu.Id).Select(m =>
                         new CheckListViewModel
                         {
                             Id = m.Id,
                             CheckList = m.Name,
                             Type = m.Type,
                             TypeLevel = m.TypeLevel,
                             Description = m.Description,
                             UpdatedAt = m.UpdatedAt,
                             UpdatedBy = m.UpdatedBy.DisplayName,
                             IsActive = m.IsActive,
                             ParentId = m.ParentId,
                             ColorCode = m.ColorCode,
                         }).ToList();

                foreach (var mapping in lstChecklistMappingPetco.OrderBy(t => t.InsertedAt))
                {
                    switch (mapping.Action)
                    {
                        case Constant.ChecklistMappingAction.Add:
                            {
                                if (mapping.CheckListId.HasValue)
                                {
                                    var checklist = query
                                        .Where(t => t.Id == mapping.CheckListId.Value).Select(m =>
                                            new CheckListViewModel
                                            {
                                                Id = m.Id,
                                                CheckList = m.Name,
                                                Type = m.Type,
                                                TypeLevel = m.TypeLevel,
                                                Description = m.Description,
                                                UpdatedAt = m.UpdatedAt,
                                                UpdatedBy = m.UpdatedBy.DisplayName,
                                                IsActive = m.IsActive,
                                                ParentId = m.ParentId,

                                            }).FirstOrDefault();
                                    if (checklist != null)
                                    {
                                        lstMasterChecklistPETCO.Add(checklist);
                                    }
                                }

                                break;
                            }

                        case Constant.ChecklistMappingAction.Update:
                            {
                                if (mapping.CheckListId.HasValue)
                                {
                                    var checklist =
                                        lstMasterChecklistPETCO.FirstOrDefault(t => t.Id == mapping.CheckListId.Value);
                                    if (checklist != null)
                                    {
                                        checklist.CheckList = mapping.Name;
                                        checklist.IsActive = true;
                                    }

                                    else if (checklist == null && !isShowInactive)
                                    {
                                        var checklistagain = query
                                            .Where(t => t.Id == mapping.CheckListId.Value).Select(m =>
                                                new CheckListViewModel
                                                {
                                                    Id = m.Id,
                                                    CheckList = m.Name,
                                                    Type = m.Type,
                                                    TypeLevel = m.TypeLevel,
                                                    Description = m.Description,
                                                    UpdatedAt = m.UpdatedAt,
                                                    UpdatedBy = m.UpdatedBy != null ? m.UpdatedBy.DisplayName : string.Empty,
                                                    IsActive = m.IsActive,
                                                    ParentId = m.ParentId,

                                                }).FirstOrDefault();

                                        if (checklistagain != null)
                                        {
                                            lstMasterChecklistPETCO.Add(checklistagain);
                                        }
                                    }

                                }

                                break;
                            }

                        case Constant.ChecklistMappingAction.Inactive:
                            {

                                if (mapping.CheckListId.HasValue)
                                {
                                    var checklist =
                                        lstMasterChecklistPETCO.FirstOrDefault(
                                            t => t.Id == mapping.CheckListId.Value);
                                    if (checklist != null)
                                    {
                                        if (isShowInactive)
                                        {
                                            if (!string.IsNullOrEmpty(mapping.Name))
                                            {
                                                checklist.CheckList = mapping.Name;
                                            }

                                            checklist.IsActive = false;
                                        }
                                        else
                                        {
                                            lstMasterChecklistPETCO.Remove(checklist);
                                        }
                                    }
                                }


                                break;
                            }
                    }
                }

                lstMasterChecklist.AddRange(lstMasterChecklistPETCO);
            }
            return lstMasterChecklist;
        }
    }
}
