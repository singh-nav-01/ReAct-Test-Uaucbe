using IP.Products.Model.UAUCIntegration;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Helpers;
using Petronas.Model.Entities.MasterData;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUCIntegration
{
    public partial class SyncDataFromHseHandler : BaseHandler, ICommandHandler<UAUCIntegrationModel, List<IntegrationResponseModel>>
    {
        #region LocationType

        private async Task<bool> CreateMdLocationType(LocationTypeIntegrationModel request)
        {
            try
            {
                var repository = unitOfWork.MDLocationTypeRepository;
                // validate
                var exist = await repository.GetQuery(true).AnyAsync(x => x.Name == request.Name);

                var enterpriseId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                    .Where(c => c.UhseTenantId == request.TenantId)
                    .Select(d => d.Id).FirstOrDefaultAsync();

                //if (enterpriseId == null)
                //    throw new ArgumentException(Constant.ErrorFromServer + "Can not detect enterprise. Please try again!");

                if (exist)
                {
                    throw new ArgumentException(Constant.ErrorFromServer + "The Location Type Name already exists.");
                }

                var InserterUserName = StringFormatHelper.AddCredentialSource(request.InsertedByName);
                var inserter = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == InserterUserName).FirstOrDefaultAsync();
                if (inserter == null)
                {
                    inserter = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == request.InsertedByName).FirstOrDefaultAsync();
                }

                var UpdaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
                var updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == UpdaterUserName).FirstOrDefaultAsync();
                if (updater == null)
                {
                    updater = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
                }

                var entity = new Model.Entities.MDLocationType
                {
                    Id = Guid.NewGuid(),
                    Name = request.Name,
                    Description = request.Description,
                    IsActive = true,
                    MDEnterpriseId = enterpriseId,
                    IsDeleted = request.IsDeleted,
                    InsertedAt = request.InsertedAt,
                    InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty,
                    UpdatedAt = request.UpdatedAt,
                    UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty
                };

                repository.AddWithoutLog(entity);

                await unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception e)
            {
                return false;
            }

        }

        private async Task<bool> UpdateMdLocationType(LocationTypeIntegrationModel request)
        {
            try
            {
                var repository = unitOfWork.MDLocationTypeRepository;

                var entity = await repository.GetQuery(true).SingleOrDefaultAsync(i => i.Name == request.Name);

                var enterpriseId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                    .Where(c => c.UhseTenantId == request.TenantId)
                    .Select(d => d.Id).FirstOrDefaultAsync();

                //if (enterpriseId == null)
                //    throw new ArgumentException(Constant.ErrorFromServer + "Can not detect enterprise. Please try again!");

                if (entity == null)
                    return false;  //no entity found

                var UpdaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
                var updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == UpdaterUserName).FirstOrDefaultAsync();
                if (updater == null)
                {
                    updater = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
                }

                entity.Name = request.Name;
                entity.Description = request.Description;
                entity.IsActive = request.IsActive;
                entity.MDEnterpriseId = enterpriseId;
                entity.UpdatedAt = request.UpdatedAt;
                entity.UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty;

                repository.UpdateWithoutLog(entity);

                await unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        #endregion

        #region Location

        private async Task<bool> CreateMdLocation(LocationIntegrationModel request)
        {
            try
            {
                var repository = unitOfWork.MDLocationRepository;
                // validate
                var exist = await repository.GetQuery(true).AnyAsync(x => x.Id == request.Id);
                if (exist)
                {
                    throw new ArgumentException(Constant.ErrorFromServer + "The Location already exists.");
                }

                var defaultOrder = unitOfWork.MDLocationRepository.GetQuery()
                                       .Count(m => m.LocationParentId == request.ParentLocationId) + 1;

                var enterpriseId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                    .Where(c => c.UhseTenantId == request.TenantId)
                    .Select(d => d.Id).FirstOrDefaultAsync();

                //if (enterpriseId == null)
                //    throw new ArgumentException(Constant.ErrorFromServer + "Can not detect enterprise. Please try again!");

                var locationTypeId = unitOfWork.MDLocationTypeRepository.GetQuery()
                    .Where(lt => lt.Name == request.LocationTypeName)
                    .Select(lt => lt.Id).FirstOrDefault();

                var InserterUserName = StringFormatHelper.AddCredentialSource(request.InsertedByName);
                var inserter = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == InserterUserName).FirstOrDefaultAsync();
                if (inserter == null)
                {
                    inserter = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == request.InsertedByName).FirstOrDefaultAsync();
                }

                var UpdaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
                var updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == UpdaterUserName).FirstOrDefaultAsync();
                if (updater == null)
                {
                    updater = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
                }

                //var mdEnterprisePdtId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                //    .Where(c => c.Name == request.MdEnterprisePdtName)
                //    .Select(d => d.Id).FirstOrDefaultAsync();

                var entity = new Model.Entities.MDLocation
                {
                    Id = request.Id,
                    Name = request.Name,
                    LocationParentId = request.ParentLocationId,
                    IsOnShore = request.IsOnShore,
                    LocationTypeId = locationTypeId != Guid.Empty ? locationTypeId : Guid.Empty,
                    MDEnterpriseId = enterpriseId,
                    IsActive = request.IsActive,
                    Order = defaultOrder,
                    IsHideForUAUC = request.IsHideForUAUC,
                    IsDeleted = request.IsDeleted,
                    InsertedAt = request.InsertedAt,
                    InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty,
                    UpdatedAt = request.UpdatedAt,
                    UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty,
                    MDEnterprisePdtId = request.MDEnterprisePdtId
                };

                repository.AddWithoutLog(entity);

                await unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception e)
            {
                return false;
            }

        }

        private async Task<bool> UpdateMdLocation(LocationIntegrationModel request)
        {
            try
            {
                var repository = unitOfWork.MDLocationRepository;

                var entity = await repository.GetQuery(true).SingleOrDefaultAsync(i => i.Id == request.Id);

                var enterpriseId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                    .Where(c => c.UhseTenantId == request.TenantId)
                    .Select(d => d.Id).FirstOrDefaultAsync();

                //if (enterpriseId == null)
                //    throw new ArgumentException(Constant.ErrorFromServer + "Can not detect enterprise. Please try again!");

                var locationTypeId = unitOfWork.MDLocationTypeRepository.GetQuery()
                    .Where(lt => lt.Name == request.LocationTypeName)
                    .Select(lt => lt.Id).FirstOrDefault();

                var UpdaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
                var updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == UpdaterUserName).FirstOrDefaultAsync();
                if (updater == null)
                {
                    updater = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
                }

                //var mdEnterprisePdtId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                //    .Where(c => c.Name == request.MdEnterprisePdtName)
                //    .Select(d => d.Id).FirstOrDefaultAsync();

                if (entity == null)
                    return false;  //no entity found

                entity.Name = request.Name;
                entity.IsOnShore = request.IsOnShore;
                entity.LocationTypeId = locationTypeId != Guid.Empty ? locationTypeId : Guid.Empty;
                entity.LocationParentId = request.ParentLocationId;
                entity.IsActive = request.IsActive;
                entity.MDEnterpriseId = enterpriseId;
                entity.IsHideForUAUC = request.IsHideForUAUC;
                entity.UpdatedAt = request.UpdatedAt;
                entity.UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty;
                entity.MDEnterprisePdtId = request.MDEnterprisePdtId;

                repository.UpdateWithoutLog(entity);

                await unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception e)
            {
                return false;
            }

        }

        #endregion

        #region CheckList

        private async Task<bool> UpdateChecklist(CheckListIntegrationModel request)
        {
            var entity = await unitOfWork.MDCheckListRepository.GetQuery(true)
                .Where(a => a.Id == request.Id).FirstOrDefaultAsync();
            if (entity != null)
            {

                var inserterUserName = StringFormatHelper.AddCredentialSource(request.InsertedByName);
                var inserter = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == inserterUserName).FirstOrDefaultAsync();
                if (inserter == null)
                {
                    inserter = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == request.InsertedByName).FirstOrDefaultAsync();
                }

                var updaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
                var updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == updaterUserName).FirstOrDefaultAsync();
                if (updater == null)
                {
                    updater = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
                }

                entity.Description = request.Description;
                entity.Name = request.Name;
                entity.IsActive = request.IsActive;
                entity.Type = request.Type;
                entity.ParentEnterpriseChecklistId = null;
                entity.InsertedAt = request.InsertedAt;
                entity.InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty;
                entity.UpdatedAt = request.UpdatedAt;
                entity.UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty;

                unitOfWork.MDCheckListRepository.UpdateWithoutLog(entity);

                await unitOfWork.SaveChangesAsync();
                return true;
            }

            return false;
        }

        private async Task<bool> CreateCheckList(CheckListIntegrationModel request)
        {
            var enterpriseId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Where(c => c.UhseTenantId == request.TenantId)
                .Select(d => d.Id).FirstOrDefaultAsync();

            if (enterpriseId == null)
                throw new ArgumentException(Constant.ErrorFromServer + "Can not detect enterprise. Please try again!");

            var isExisted = await unitOfWork.MDCheckListRepository.GetQuery(true).AnyAsync(x => x.Id == request.Id);

            if (isExisted)
            {
                throw new ArgumentException($"The {request.Name} already exists.");
            }

            var inserterUserName = StringFormatHelper.AddCredentialSource(request.InsertedByName);
            var inserter = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == inserterUserName).FirstOrDefaultAsync();
            if (inserter == null)
            {
                inserter = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.InsertedByName).FirstOrDefaultAsync();
            }

            var updaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
            var updater = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == updaterUserName).FirstOrDefaultAsync();
            if (updater == null)
            {
                updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
            }

            //var entity = new Model.Entities.MDCheckList
            //{
            //    Id = Guid.NewGuid(),
            //    Name = request.Name,
            //    Description = request.Description,
            //    Type = request.Type,
            //    IsActive = request.IsActive,
            //    MDEnterpriseId = enterpriseId,
            //    IsDeleted = request.IsDeleted,
            //    InsertedAt = request.InsertedAt,
            //    InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty,
            //    UpdatedAt = request.UpdatedAt,
            //    UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty
            //};

            //if (!string.IsNullOrEmpty(request.ParentChecklistName))
            //{
            //    var parentChecklist =  unitOfWork.MDCheckListRepository.
            //       GetQuery(true).FirstOrDefault(t => t.Name == request.ParentChecklistName);
            //    if (parentChecklist != null)
            //    {
            //        entity.ParentId = parentChecklist.Id;
            //    }
            //}

            //var checklistMappingEnterprise = new MDCheckListEnterpriseMapping()
            //{
            //    CheckListId = entity.Id,
            //    Id = Guid.NewGuid(),
            //    Action = Constant.ChecklistMappingAction.Add,
            //    MDEnterpriseId = enterpriseId,
            //    IsActive = true,
            //    InsertedAt = DateTime.Now,
            //    InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty,
            //    UpdatedAt = DateTime.Now,
            //    UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty
            //};

            //unitOfWork.MDCheckListEnterpriseMapping.AddWithoutLog(checklistMappingEnterprise);

            //unitOfWork.MDCheckListRepository.AddWithoutLog(entity);

            var typelevel = Constant.TypeLevelCheckList.OPU;

            Guid insertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty;
            Guid updatedById = updater != null ? (Guid)updater.Id : Guid.Empty;

            var entity = new Model.Entities.MDCheckList
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                Type = request.Type,
                TypeLevel = typelevel,
                IsActive = request.IsActive,
                MDEnterpriseId = enterpriseId,
                NewMdEnterpriseId = enterpriseId,
                //ParentEnterpriseChecklistId = referenceId,
                InsertedAt = request.InsertedAt,
                InsertedById = insertedById,
                UpdatedAt = request.UpdatedAt,
                UpdatedById = updatedById,
                ParentId = request.ParentId
            };
            if (request.Id != Guid.Empty)
            {
                entity.Id = request.Id;
            }

            unitOfWork.MDCheckListRepository.AddWithoutLog(entity);

            return await unitOfWork.SaveChangesAsync() > 0;
        }

        public void AddChecklist(Guid mdEnterpriseGroupId, List<Guid> allMdEnterpriseOpudIds,
            List<Model.Entities.MDEnterprise> mdEnterpriseSelecteds, List<Guid> mdEnterpriseExistedIds,
            Guid mdEnterpriseId, Guid? referenceId, CheckListIntegrationModel request, string typelevel,
            Guid insertedById, Guid updatedById)
        {
            var isCheck = mdEnterpriseExistedIds.Contains(mdEnterpriseId);
            if (isCheck)
            {
                return;
            }
            var entity = new Model.Entities.MDCheckList
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                Type = request.Type,
                TypeLevel = typelevel,
                IsActive = request.IsActive,
                MDEnterpriseId = mdEnterpriseId,
                NewMdEnterpriseId = mdEnterpriseId,
                ParentEnterpriseChecklistId = referenceId,
                InsertedAt = request.InsertedAt,
                InsertedById = insertedById,
                UpdatedAt = request.UpdatedAt,
                UpdatedById = updatedById,
                ParentId = request.ParentId
            };
            if (request.Id != Guid.Empty)
            {
                entity.Id = request.Id;
            }
            unitOfWork.MDCheckListRepository.AddWithoutLog(entity);

            foreach (var item in mdEnterpriseSelecteds.Where(c => c.EnterpriseParentId == mdEnterpriseId))
            {
                if (item.Id == mdEnterpriseGroupId)
                {
                    typelevel = Constant.TypeLevelCheckList.Group;
                }
                else if (allMdEnterpriseOpudIds.Contains(item.Id))
                {
                    typelevel = Constant.TypeLevelCheckList.OPU;
                }
                else
                {
                    typelevel = Constant.TypeLevelCheckList.BU;
                }

                AddChecklist(mdEnterpriseGroupId, allMdEnterpriseOpudIds,
                    mdEnterpriseSelecteds, mdEnterpriseExistedIds, item.Id, entity.Id,
                    request, typelevel, insertedById, updatedById);
            }
        }

        #endregion

        #region Activity
        private async Task<bool> UpdateActivity(ActivityIntegrationViewModel request)
        {
            var mdActivities = unitOfWork.MDActivityRepository.GetQuery(true);

            var entity = await unitOfWork.MDActivityRepository.GetQuery(true)
                .Where(a => a.Id == request.Id).FirstOrDefaultAsync();

            if (entity != null)
            {
                var enterpriseId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                    .Where(c => c.UhseTenantId == request.TenantId)
                    .Select(d => d.Id).FirstOrDefaultAsync();

                var inserterUserName = StringFormatHelper.AddCredentialSource(request.InsertedByName);
                var inserter = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == inserterUserName).FirstOrDefaultAsync();
                if (inserter == null)
                {
                    inserter = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == request.InsertedByName).FirstOrDefaultAsync();
                }

                var updaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
                var updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == updaterUserName).FirstOrDefaultAsync();
                if (updater == null)
                {
                    updater = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
                }


                entity.Description = request.Description;
                entity.Name = request.Name;
                entity.IsActive = request.IsActive;
                entity.ParentEnterpriseActivityId = null;
                entity.InsertedAt = request.InsertedAt;
                entity.InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty;
                entity.UpdatedAt = request.UpdatedAt;
                entity.UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty;

                unitOfWork.MDActivityRepository.UpdateWithoutLog(entity);

                //update list child
                var lstActivityIds = new List<Guid>();
                var childActivityIds = GetAllChildActivity(unitOfWork, lstActivityIds, entity.Id);

                foreach (var item in childActivityIds)
                {
                    var activityItem = mdActivities.FirstOrDefault(c => c.Id == item);
                    if (activityItem != null)
                    {
                        activityItem.Description = request.Description;
                        activityItem.Name = request.Name;
                        activityItem.InsertedAt = request.InsertedAt;
                        activityItem.InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty;
                        activityItem.UpdatedAt = request.UpdatedAt;
                        activityItem.UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty;
                        unitOfWork.MDActivityRepository.Update(activityItem);
                    }
                }

                await unitOfWork.SaveChangesAsync();
                return true;
            }

            return false;
        }

        private async Task<bool> CreateActivity(ActivityIntegrationViewModel request)
        {
            var enterpriseId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Where(c => c.UhseTenantId == request.TenantId)
                .Select(d => d.Id).FirstOrDefaultAsync();

            if (enterpriseId == null)
                throw new ArgumentException(Constant.ErrorFromServer + "Can not detect enterprise. Please try again!");

            var mdEnterpriseIds = EnterpriseHelper.GetListEnterpriseIdByEnterpriseIdParent(unitOfWork, enterpriseId);

            var mdEnterpriseGroupId = unitOfWork.MDEnterpriseRepository.GetQuery(true)
                .Where(c => c.EnterpriseParentId == null).Select(c => c.Id).FirstOrDefault();

            var allMdEnterpriseParentIds = unitOfWork.MDEnterpriseRepository.GetQuery(true)
              .Where(c => c.EnterpriseParentId.HasValue).Select(c => c.EnterpriseParentId.Value).ToList();

            var allMdEnterpriseOpudIds = unitOfWork.MDEnterpriseRepository.GetQuery(true)
                .Where(c => !allMdEnterpriseParentIds.Contains(c.Id)).Select(c => c.Id).ToList();

            var isExisted = await unitOfWork.MDActivityRepository.GetQuery(true).AnyAsync(x => x.Name == request.Name);

            if (isExisted)
            {
                throw new ArgumentException($"The {request.Name} already exists.");
            }

            var inserterUserName = StringFormatHelper.AddCredentialSource(request.InsertedByName);
            var inserter = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == inserterUserName).FirstOrDefaultAsync();
            if (inserter == null)
            {
                inserter = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.InsertedByName).FirstOrDefaultAsync();
            }

            var updaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
            var updater = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == updaterUserName).FirstOrDefaultAsync();
            if (updater == null)
            {
                updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
            }

            var typelevel = String.Empty;
            if (enterpriseId == mdEnterpriseGroupId)
            {
                typelevel = Constant.TypeLevelActivity.Master;
            }
            else if (allMdEnterpriseOpudIds.Contains(enterpriseId))
            {
                typelevel = Constant.TypeLevelActivity.OPU;
            }
            else
            {
                typelevel = Constant.TypeLevelActivity.BU;
            }

            Guid insertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty;
            Guid updatedById = updater != null ? (Guid)updater.Id : Guid.Empty;

            var mdEnterpriseSelecteds = unitOfWork.MDEnterpriseRepository.GetQuery(true)
                    .Where(c => mdEnterpriseIds.Contains(c.Id)).ToList();

            var mdEnterpriseExistedIds = unitOfWork.MDActivityRepository.GetQuery(true)
                    .Where(c => c.Name == request.Name).Select(c => c.MDEnterpriseId).ToList();


            AddActivity(mdEnterpriseGroupId, allMdEnterpriseOpudIds,
                mdEnterpriseSelecteds, mdEnterpriseExistedIds, enterpriseId, null,
                request, typelevel, insertedById, updatedById);

            return await unitOfWork.SaveChangesAsync() > 0;
        }


        public void AddActivity(Guid mdEnterpriseGroupId, List<Guid> allMdEnterpriseOpudIds,
           List<Model.Entities.MDEnterprise> mdEnterpriseSelecteds, List<Guid> mdEnterpriseExistedIds,
           Guid mdEnterpriseId, Guid? referenceId, ActivityIntegrationViewModel request, string typelevel,
           Guid insertedById, Guid updatedById)
        {
            var isCheck = mdEnterpriseExistedIds.Contains(mdEnterpriseId);
            if (isCheck)
            {
                return;
            }
            var entity = new Model.Entities.MDActivity
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                TypeLevel = typelevel,
                IsActive = request.IsActive,
                MDEnterpriseId = mdEnterpriseId,
                ParentEnterpriseActivityId = referenceId,
                InsertedAt = request.InsertedAt,
                InsertedById = insertedById,
                UpdatedAt = request.UpdatedAt,
                UpdatedById = updatedById,
            };
            if (request.Id != Guid.Empty)
            {
                entity.Id = request.Id;
            }
            unitOfWork.MDActivityRepository.AddWithoutLog(entity);

            foreach (var item in mdEnterpriseSelecteds.Where(c => c.EnterpriseParentId == mdEnterpriseId))
            {
                if (item.Id == mdEnterpriseGroupId)
                {
                    typelevel = Constant.TypeLevelActivity.Master;
                }
                else if (allMdEnterpriseOpudIds.Contains(item.Id))
                {
                    typelevel = Constant.TypeLevelActivity.OPU;
                }
                else
                {
                    typelevel = Constant.TypeLevelActivity.BU;
                }

                AddActivity(mdEnterpriseGroupId, allMdEnterpriseOpudIds,
                    mdEnterpriseSelecteds, mdEnterpriseExistedIds, item.Id, entity.Id,
                    request, typelevel, insertedById, updatedById);
            }
        }


        public static List<Guid> GetAllChildActivity(IPetronasUnitOfWork unitOfWork, List<Guid> lstCheckListIds, Guid parentId)
        {

            var lstChildQuery = unitOfWork.MDActivityRepository.GetQuery(true)
                .Where(l => l.ParentEnterpriseActivityId.HasValue && l.ParentEnterpriseActivityId == parentId)
                .Select(t => t.Id);

            var lstChildIds = lstChildQuery.ToList();


            if (lstChildIds.Any())
            {
                foreach (var child in lstChildIds)
                {
                    lstCheckListIds.Add(child);
                    parentId = child;
                    GetAllChildActivity(unitOfWork, lstCheckListIds, child);
                }
            }

            return lstCheckListIds;

        }

        #endregion

        #region FindingCategory

        private async Task<bool> CreateFindingCategory(FindingCategoryIntegrationModel request)
        {

            var hasFindingCategoryDuplicated = await unitOfWork.MDFindingCategoryRepository
                .GetQuery()
                .AnyAsync(x => x.Name == request.Name);

            if (hasFindingCategoryDuplicated)
            {
                throw new ArgumentException($"The finding category {request.Name} is duplicated.");
            }

            var enterpriseId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Where(c => c.UhseTenantId == request.TenantId)
                .Select(d => d.Id).FirstOrDefaultAsync();

            //if (enterpriseId == null)
            //    throw new ArgumentException(Constant.ErrorFromServer + "Can not detect enterprise. Please try again!");

            var InserterUserName = StringFormatHelper.AddCredentialSource(request.InsertedByName);
            var inserter = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == InserterUserName).FirstOrDefaultAsync();
            if (inserter == null)
            {
                inserter = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.InsertedByName).FirstOrDefaultAsync();
            }

            var UpdaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
            var updater = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == UpdaterUserName).FirstOrDefaultAsync();
            if (updater == null)
            {
                updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
            }


            var entity = new Model.Entities.MDFindingCategory
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                IsActive = request.IsActive,
                RequireLeastOneActionItem = request.RequireLeastOneActionItem,
                ForOtherModules = request.ForOtherModules,
                ForUAUC = request.ForUAUC,
                MDEnterpriseId = enterpriseId,
                IsDeleted = request.IsDeleted,
                InsertedAt = request.InsertedAt,
                InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty,
                UpdatedAt = request.UpdatedAt,
                UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty,
            };

            unitOfWork.MDFindingCategoryRepository.AddWithoutLog(entity);
            await unitOfWork.SaveChangesAsync();
            return true;
        }

        private async Task<bool> UpdateFindingCategory(FindingCategoryIntegrationModel request)
        {
            var entity = await unitOfWork.MDFindingCategoryRepository.GetQuery(true).FirstOrDefaultAsync(m => m.Name == request.Name);

            var enterpriseId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Where(c => c.UhseTenantId == request.TenantId)
                .Select(d => d.Id).FirstOrDefaultAsync();

            //if (enterpriseId == null)
            //    throw new ArgumentException(Constant.ErrorFromServer + "Can not detect enterprise. Please try again!");

            var UpdaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
            var updater = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == UpdaterUserName).FirstOrDefaultAsync();
            if (updater == null)
            {
                updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
            }

            //update data
            entity.Name = request.Name;
            entity.Description = request.Description;
            entity.IsActive = request.IsActive;
            entity.RequireLeastOneActionItem = request.RequireLeastOneActionItem;
            entity.ForOtherModules = request.ForOtherModules;
            entity.ForUAUC = request.ForUAUC;
            entity.MDEnterpriseId = enterpriseId;
            entity.UpdatedAt = request.UpdatedAt;
            entity.UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty;

            unitOfWork.MDFindingCategoryRepository.UpdateWithoutLog(entity);
            await unitOfWork.SaveChangesAsync();

            return true;
        }

        #endregion

        #region Priority

        private async Task<bool> CreatePriority(PriorityIntegrationModel request)
        {
            try
            {
                var hasPriorityDuplicated = await unitOfWork.PriorityRepository
                    .GetQuery()
                    .AnyAsync(x => x.Name == request.Name);

                var enterpriseId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                    .Where(c => c.UhseTenantId == request.TenantId)
                    .Select(d => d.Id).FirstOrDefaultAsync();

                //if (enterpriseId == null)
                //    throw new ArgumentException(Constant.ErrorFromServer + "Can not detect enterprise. Please try again!");

                if (hasPriorityDuplicated)
                {
                    throw new ArgumentException($"The priority {request.Name} is duplicated.");
                }

                var InserterUserName = StringFormatHelper.AddCredentialSource(request.InsertedByName);
                var inserter = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == InserterUserName).FirstOrDefaultAsync();
                if (inserter == null)
                {
                    inserter = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == request.InsertedByName).FirstOrDefaultAsync();
                }

                var UpdaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
                var updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == UpdaterUserName).FirstOrDefaultAsync();
                if (updater == null)
                {
                    updater = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
                }

                var priority = new Model.Entities.Priority
                {
                    Id = Guid.NewGuid(),
                    Description = request.Description,
                    Name = request.Name,
                    IsActive = request.IsActive,
                    Duration = request.Duration,
                    DurationCategory = request.DurationCategory,
                    Status = request.IsActive ? Constant.STATUS_ACTIVE : Constant.STATUS_INACTIVE,
                    MDEnterpriseId = enterpriseId,
                    IsDeleted = request.IsDeleted,
                    InsertedAt = request.InsertedAt,
                    InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty,
                    UpdatedAt = request.UpdatedAt,
                    UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty
                };
                unitOfWork.PriorityRepository.AddWithoutLog(priority);
                await unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        private async Task<bool> UpdatePriority(PriorityIntegrationModel request)
        {
            try
            {
                var entity = await unitOfWork.PriorityRepository.GetQuery().FirstOrDefaultAsync(m => m.Name == request.Name);

                var enterpriseId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                    .Where(c => c.UhseTenantId == request.TenantId)
                    .Select(d => d.Id).FirstOrDefaultAsync();

                //if (enterpriseId == null)
                //    throw new ArgumentException(Constant.ErrorFromServer + "Can not detect enterprise. Please try again!");

                var UpdaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
                var updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == UpdaterUserName).FirstOrDefaultAsync();
                if (updater == null)
                {
                    updater = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
                }


                if (entity == null) return false;  //no entity found

                //update data
                entity.Description = request.Description;
                entity.Name = request.Name;
                entity.Duration = request.Duration;
                entity.DurationCategory = request.DurationCategory;
                entity.IsActive = request.IsActive;
                entity.MDEnterpriseId = enterpriseId;
                entity.UpdatedAt = request.UpdatedAt;
                entity.UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty;


                unitOfWork.PriorityRepository.UpdateWithoutLog(entity);
                await unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }


        #endregion

        #region

        private async Task<bool> CreateOrganization(OrganizationIntegrationModel request)
        {
            try
            {
                var hasPriorityDuplicated = await unitOfWork.MDOrganizationRepository
                    .GetQuery()
                    .AnyAsync(x => x.Name == request.Name);

                var enterpriseId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                    .Where(c => c.UhseTenantId == request.TenantId)
                    .Select(d => d.Id).FirstOrDefaultAsync();

                //if (enterpriseId == null)
                //    throw new ArgumentException(Constant.ErrorFromServer + "Can not detect enterprise. Please try again!");

                if (hasPriorityDuplicated)
                {
                    throw new ArgumentException($"The priority {request.Name} is duplicated.");
                }

                var InserterUserName = StringFormatHelper.AddCredentialSource(request.InsertedByName);
                var inserter = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == InserterUserName).FirstOrDefaultAsync();
                if (inserter == null)
                {
                    inserter = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == request.InsertedByName).FirstOrDefaultAsync();
                }

                var UpdaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
                var updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == UpdaterUserName).FirstOrDefaultAsync();
                if (updater == null)
                {
                    updater = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
                }

                var organization = new MDOrganization
                {
                    Id = request.Id,
                    Description = request.Description,
                    Name = request.Name,
                    OrganizationStatus = request.OrganizationStatus,
                    Code = request.Code,
                    Type = request.Type,
                    ShortName = request.ShortName,
                    RegistrationDate = request.RegistrationDate,
                    RegistrationNumber = request.RegistrationNumber,
                    ContactNumber = request.ContactNumber,
                    FaxNumber = request.FaxNumeber,
                    Url = request.Url,
                    OrganizationType = request.OrganizationType,
                    MDEnterpriseId = enterpriseId,
                    IsDeleted = request.IsDeleted,
                    InsertedAt = request.InsertedAt,
                    InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty,
                    UpdatedAt = request.UpdatedAt,
                    UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty,
                    IsActive = true
                };
                unitOfWork.MDOrganizationRepository.AddWithoutLog(organization);
                await unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        private async Task<bool> UpdateOrganization(OrganizationIntegrationModel request)
        {
            try
            {
                var entity = await unitOfWork.MDOrganizationRepository.GetQuery().FirstOrDefaultAsync(m => m.Name == request.Name);

                var enterpriseId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                    .Where(c => c.UhseTenantId == request.TenantId)
                    .Select(d => d.Id).FirstOrDefaultAsync();

                //if (enterpriseId == null)
                //    throw new ArgumentException(Constant.ErrorFromServer + "Can not detect enterprise. Please try again!");

                var UpdaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
                var updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == UpdaterUserName).FirstOrDefaultAsync();
                if (updater == null)
                {
                    updater = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
                }


                if (entity == null) return false;  //no entity found

                //update data
                entity.Description = request.Description;
                entity.Name = request.Name;
                entity.OrganizationStatus = request.OrganizationStatus;
                entity.Code = request.Code;
                entity.Type = request.Type;
                entity.ShortName = request.ShortName;
                entity.RegistrationNumber = request.RegistrationNumber;
                entity.RegistrationDate = request.RegistrationDate;
                entity.ContactNumber = request.ContactNumber;
                entity.FaxNumber = request.FaxNumeber;
                entity.Url = request.Url;
                entity.OrganizationType = entity.OrganizationType;
                entity.MDEnterpriseId = enterpriseId;
                entity.UpdatedAt = request.UpdatedAt;
                entity.UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty;


                unitOfWork.MDOrganizationRepository.UpdateWithoutLog(entity);
                await unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        #endregion
    }

}
