using Newtonsoft.Json;
using Petronas.Core.Command;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.MDEnterprise;
using Petronas.Domain.ViewModel.MasterData;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using static Petronas.Core.Common.Constant;

namespace Petronas.Domain.Handlers.MasterData.MDEnterprise
{
    public class EnterpriseIntegrationHandler : BaseHandler, ICommandHandler<EnterpriseIntegrationCommand, bool>
    {
        public EnterpriseIntegrationHandler(IPetronasUnitOfWork unitOfWork) :
          base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(EnterpriseIntegrationCommand request)
        {
            try
            {
                var apiUrl = CommonHelper.GetAppSetting(Configuration.MyHsseRoute);
                var url = CommonHelper.GetAppSetting(Configuration.MyHsseURL);

                var client = new HttpClient { BaseAddress = new Uri(url) };
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var response = await client.GetAsync(apiUrl);
                if (!response.IsSuccessStatusCode) return false;

                var result = await response.Content.ReadAsStringAsync();
                var enterpriseSyncViewModel = JsonConvert.DeserializeObject<EnterpriseSyncViewModel>(result);
                if (enterpriseSyncViewModel == null) return false;

                if (enterpriseSyncViewModel.EnterpriseTypes != null)
                {
                    await HandleEnterpriseType(enterpriseSyncViewModel.EnterpriseTypes);
                }

                if (enterpriseSyncViewModel.Countries != null)
                {
                    await HandleCountry(enterpriseSyncViewModel.Countries);
                }

                if (enterpriseSyncViewModel.Enterprises != null)
                {
                    await HandleEnterprise(enterpriseSyncViewModel.Enterprises);
                }

                await unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        private async Task HandleEnterprise(List<EnterpriseSyncModel> listEnterpriseSyncModel)
        {
            try
            {
                LoggerHelper.WriteLog("Handle Enterprise From MyHsse Starting...!");

                var mdEnterprises = await unitOfWork.MDEnterpriseRepository.GetQuery(true).ToListAsync();

                foreach (var enterpriseSyncModel in listEnterpriseSyncModel)
                {
                    var enterpriseType = await unitOfWork.EnumerationItemRepository.GetQuery(true)
                    .FirstOrDefaultAsync(e => e.Id == enterpriseSyncModel.EnterpriseTypeId);

                    var parentEnterprise = await unitOfWork.MDEnterpriseRepository.GetQuery(true)
                        .FirstOrDefaultAsync(x => enterpriseSyncModel.EnterpriseParentId.HasValue && x.Id == enterpriseSyncModel.EnterpriseParentId.Value);

                    if ((enterpriseType == null) ||
                        (enterpriseSyncModel.EnterpriseParentId.HasValue && parentEnterprise == null) ||
                        (enterpriseSyncModel.EnterpriseTypeId == null))
                    {
                        LoggerHelper.WriteLog("Cannot find Enterprise Type or Parent Enterprise for Updating Enterprise from myHsse..!");
                    }
                    else
                    {
                        var enterpriseItem = mdEnterprises.FirstOrDefault(e => e.Id == enterpriseSyncModel.Id);

                        if (enterpriseItem == null)
                        {
                            LoggerHelper.WriteLog("Create New Enterprise From MyHsse Starting...!");

                            #region Create new Enterprise

                            var newEnterprise = new Model.Entities.MDEnterprise
                            {
                                Id = enterpriseSyncModel.Id,
                                Name = enterpriseSyncModel.Name,
                                AcronymName = enterpriseSyncModel.AcronymName,
                                Description = enterpriseSyncModel.Description,
                                Order = enterpriseSyncModel.Order,
                                EnterpriseTypeId = enterpriseSyncModel.EnterpriseTypeId,
                                EnterpriseParentId = enterpriseSyncModel.EnterpriseParentId.HasValue ? enterpriseSyncModel.EnterpriseParentId.Value : (Guid?)null,
                                CountryId = enterpriseSyncModel.CountryId.HasValue ? enterpriseSyncModel.CountryId.Value : (Guid?)null,
                                IsDomestic = enterpriseSyncModel.IsDomestic,
                                IsActive = enterpriseSyncModel.IsActive,
                                InsertedAt = DateTime.Now,
                                UpdatedAt = DateTime.Now,
                            };

                            unitOfWork.MDEnterpriseRepository.Add(newEnterprise);
                            unitOfWork.SaveChanges();

                            #endregion

                            LoggerHelper.WriteLog("Create New Enterprise From MyHsse Stopped...!");

                            LoggerHelper.WriteLog("Create New Checklist For New Enterprise From MyHsse Starting...!");

                            #region Create CheckList for New Enterprise

                            var lstEnterprises = unitOfWork.MDEnterpriseRepository.GetQuery(true).OrderBy(t => t.InsertedAt)
                                   .Select(t => new
                                   {
                                       t.Id,
                                       t.EnterpriseParentId,
                                       t.Name
                                   }).ToList();

                            var enterpriseId = lstEnterprises.Where(t => t.Id == enterpriseSyncModel.Id)
                                .Select(t => t.Id).FirstOrDefault();

                            if (enterpriseId != null)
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

                            #endregion

                            LoggerHelper.WriteLog("Create New Checklist For New Enterprise From MyHsse Stopped...!");

                            LoggerHelper.WriteLog("Create New Activtity For New Enterprise From MyHsse Starting...!");

                            #region Create Activity for New Enterprise

                            if (enterpriseId != null)
                            {
                                var parentEnterpriseId = lstEnterprises.Where(t => t.Id == enterpriseId)
                                   .Select(t => t.EnterpriseParentId).FirstOrDefault();

                                if (parentEnterpriseId.HasValue)
                                {
                                    var lstActivityToAdd = unitOfWork.MDActivityRepository.GetQuery(true)
                                           .Where(t => t.MDEnterpriseId == parentEnterpriseId.Value).ToList();

                                    foreach (var activityToAdd in lstActivityToAdd)
                                    {
                                        var entity = new Model.Entities.MDActivity
                                        {
                                            Name = activityToAdd.Name,
                                            MDEnterpriseId = enterpriseId,
                                            Description = activityToAdd.Description,
                                            IsActive = activityToAdd.IsActive,
                                            Id = Guid.NewGuid(),
                                            InsertedById = Guid.Empty,
                                            InsertedAt = DateTime.Now,
                                            UpdatedById = Guid.Empty,
                                            UpdatedAt = DateTime.Now,
                                            TypeLevel = activityToAdd.TypeLevel,
                                            ParentEnterpriseActivityId = activityToAdd.Id
                                        };
                                        unitOfWork.MDActivityRepository.AddWithoutLog(entity);

                                    }

                                    unitOfWork.SaveChangesWithoutDetail();
                                }
                            }

                            #endregion

                            LoggerHelper.WriteLog("Create New Activtity For New Enterprise From MyHsse Stopped...!");
                        }
                        else
                        {

                            var checklistQuery = unitOfWork.MDCheckListRepository.GetQuery(true);

                            var activityQuery = unitOfWork.MDActivityRepository.GetQuery(true);

                            LoggerHelper.WriteLog("Map Checklist For Updating Enterprise From MyHsse Starting...!");

                            #region MapMDCheckList

                            if (enterpriseSyncModel.EnterpriseParentId != null
                                && enterpriseSyncModel.EnterpriseParentId != enterpriseItem.EnterpriseParentId)
                            {

                                var listChecklistEnterprise = checklistQuery
                                                                .Where(c => c.NewMdEnterpriseId == enterpriseItem.Id).ToList();

                                foreach (var checklist in listChecklistEnterprise.Where(c => c.ParentEnterpriseChecklistId != null))
                                {

                                    var parentChecklistEnterprise = checklistQuery
                                                               .FirstOrDefault(c => c.NewMdEnterpriseId == enterpriseItem.EnterpriseParentId
                                                               && c.Name == checklist.Name);

                                    if (parentChecklistEnterprise != null)
                                    {
                                        checklist.ParentEnterpriseChecklistId = parentChecklistEnterprise.Id;

                                    }
                                    else
                                    {
                                        checklist.ParentEnterpriseChecklistId = null;
                                    }

                                    unitOfWork.MDCheckListRepository.Update(checklist);


                                }


                            }

                            #endregion

                            LoggerHelper.WriteLog("Map Checklist For Updating Enterprise From MyHsse Stopped...!");

                            LoggerHelper.WriteLog("Map Activity For Updating Enterprise From MyHsse Starting...!");

                            #region MapMDActivity

                            if (enterpriseSyncModel.EnterpriseParentId != null
                                && enterpriseSyncModel.EnterpriseParentId != enterpriseItem.EnterpriseParentId)
                            {

                                var listActivityEnterprise = activityQuery
                                                                .Where(a => a.MDEnterpriseId == enterpriseItem.Id).ToList();

                                foreach (var activity in listActivityEnterprise.Where(c => c.ParentEnterpriseActivityId != null))
                                {

                                    var parentActivityEnterprise = activityQuery
                                                               .FirstOrDefault(a => a.MDEnterpriseId == enterpriseItem.EnterpriseParentId
                                                               && a.Name == activity.Name);

                                    if (parentActivityEnterprise != null)
                                    {
                                        activity.ParentEnterpriseActivityId = parentActivityEnterprise.Id;

                                    }
                                    else
                                    {
                                        activity.ParentEnterpriseActivityId = null;
                                    }

                                    unitOfWork.MDActivityRepository.Update(activity);

                                }


                            }

                            #endregion

                            LoggerHelper.WriteLog("Map Activity For Updating Enterprise From MyHsse Stopped...!");

                            LoggerHelper.WriteLog("Update Enterprise From MyHsse Starting...!");

                            #region Update Enterprise

                            if (enterpriseSyncModel.EnterpriseParentId == Guid.Empty)
                                enterpriseSyncModel.EnterpriseParentId = null;

                            enterpriseItem.Name = enterpriseSyncModel.Name;
                            enterpriseItem.AcronymName = enterpriseSyncModel.AcronymName;
                            enterpriseItem.Description = enterpriseSyncModel.Description;
                            enterpriseItem.Order = enterpriseSyncModel.Order;
                            enterpriseItem.EnterpriseTypeId = enterpriseSyncModel.EnterpriseTypeId;
                            enterpriseItem.EnterpriseParentId = enterpriseSyncModel.EnterpriseParentId;
                            enterpriseItem.CountryId = enterpriseSyncModel.CountryId.HasValue ? enterpriseSyncModel.CountryId.Value : (Guid?)null;
                            enterpriseItem.IsDomestic = enterpriseSyncModel.IsDomestic;
                            enterpriseItem.IsActive = enterpriseSyncModel.IsActive;
                            enterpriseItem.UpdatedAt = DateTime.Now;
                            unitOfWork.MDEnterpriseRepository.Update(enterpriseItem);

                            #endregion

                            LoggerHelper.WriteLog("Update Enterprise From MyHsse Stopped...!");

                        }
                    }

                    LoggerHelper.WriteLog("Handle Enterprise From MyHsse Stopped!");

                }
            }
            catch (Exception ex)
            {
                LoggerHelper.WriteLog(ex.Message, ex);
            }
        }

        private async Task HandleEnterpriseType(List<EnterpriseTypeSyncModel> enterpriseTypeSyncModels)
        {
            try
            {
                LoggerHelper.WriteLog("Handle Enterprise Type From MyHsse Starting...!");

                var enterpriseEnumeration = await unitOfWork.EnumerationRepository.GetQuery()
                 .Include(m => m.EnumerationItems)
                 .FirstOrDefaultAsync(x => x.Name == EnumerationName.EnterpriseType);

                if (enterpriseEnumeration == null) return;

                foreach (var enterpriseTypeSyncModel in enterpriseTypeSyncModels)
                {
                    var enterpriseTypeItem = enterpriseEnumeration.EnumerationItems
                                            .FirstOrDefault(t => t.Id == enterpriseTypeSyncModel.Id);

                    if (enterpriseTypeItem == null)
                    {
                        LoggerHelper.WriteLog("Create New Enterprise Type From MyHsse Starting...!");

                        #region Create new Enterprise Type

                        var newEnterpriseType = new Model.Entities.EnumerationItem
                        {
                            Id = enterpriseTypeSyncModel.Id,
                            Name = enterpriseTypeSyncModel.Name,
                            Description = enterpriseTypeSyncModel.Description,
                            IsActive = enterpriseTypeSyncModel.IsActive,
                            EnumerationId = enterpriseEnumeration.Id,
                            InsertedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now,
                        };

                        unitOfWork.EnumerationItemRepository.Add(newEnterpriseType);

                        #endregion

                        LoggerHelper.WriteLog("Create New Enterprise Type From MyHsse Stopped...!");
                    }
                    else
                    {
                        LoggerHelper.WriteLog("Update Enterprise Type From MyHsse Starting...!");

                        #region Update Enterprise Type

                        enterpriseTypeItem.Name = enterpriseTypeSyncModel.Name;
                        enterpriseTypeItem.Description = enterpriseTypeSyncModel.Description;
                        enterpriseTypeItem.IsActive = enterpriseTypeSyncModel.IsActive;
                        enterpriseTypeItem.UpdatedAt = DateTime.Now;
                        unitOfWork.EnumerationItemRepository.Update(enterpriseTypeItem);

                        #endregion

                        LoggerHelper.WriteLog("Update Enterprise Type From MyHsse Stopped...!");

                    }
                }

                LoggerHelper.WriteLog("Handle Enterprise Type From MyHsse Stopped!");

            }

            catch (Exception ex)
            {
                LoggerHelper.WriteLog(ex.Message, ex);
            }
        }

        private async Task HandleCountry(List<CountrySyncModel> lstCountrySyncModel)
        {
            try
            {
                LoggerHelper.WriteLog("Handle Country From MyHsse Starting...!");

                var lstCountry = await unitOfWork.CountryRepository.GetQuery(true).ToListAsync();

                foreach (var countrySyncModel in lstCountrySyncModel)
                {
                    var countryItem = lstCountry
                        .FirstOrDefault(c => c.Id == countrySyncModel.Id);

                    if (countryItem == null)
                    {
                        LoggerHelper.WriteLog("Create New Country From MyHsse Starting...!");

                        #region Create new Country

                        var newCountry = new Model.Entities.Country
                        {
                            Id = countrySyncModel.Id,
                            Name = countrySyncModel.Name,
                            Description = countrySyncModel.Description,
                            IsActive = countrySyncModel.IsActive,
                            InsertedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now,
                        };

                        unitOfWork.CountryRepository.Add(newCountry);

                        #endregion

                        LoggerHelper.WriteLog("Create New Country From MyHsse Stopped...!");

                    }
                    else
                    {
                        LoggerHelper.WriteLog("Update Country From MyHsse Starting...!");

                        #region Update Country

                        countryItem.Name = countrySyncModel.Name;
                        countryItem.Description = countrySyncModel.Description;
                        countryItem.IsActive = countrySyncModel.IsActive;
                        countryItem.UpdatedAt = DateTime.Now;
                        unitOfWork.CountryRepository.Update(countryItem);

                        #endregion

                        LoggerHelper.WriteLog("Update New Country From MyHsse Stopped...!");

                    }

                }

                LoggerHelper.WriteLog("Handle Country From MyHsse Stopped!");

            }
            catch (Exception ex)
            {
                LoggerHelper.WriteLog(ex.Message, ex);
            }

        }
    }
}
