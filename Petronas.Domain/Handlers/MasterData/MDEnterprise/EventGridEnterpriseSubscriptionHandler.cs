using Newtonsoft.Json;
using Petronas.Core.Command;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.MDEnterprise;
using Petronas.Domain.ViewModel.MasterData;
using Petronas.Model.Entities.Workflow;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using static Petronas.Core.Common.Constant;

namespace Petronas.Domain.Handlers.MasterData.MDEnterprise
{
    public class EventGridEnterpriseSubscriptionHandler : BaseHandler, ICommandHandler<EventGridEnterpriseSubscriptionCommand, bool>
    {
        public EventGridEnterpriseSubscriptionHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(EventGridEnterpriseSubscriptionCommand request)
        {

            try
            {
                var gridItem = new EventGridLog
                {
                    Data = request.Data,
                    Subject = request.Subject,
                    EventType = request.SubjectEventType,
                    Log = request.Log,
                    IsDeleted = true
                };

                unitOfWork.EventGridLogRepository.Add(gridItem);
                await unitOfWork.SaveChangesAsync();

                if (string.IsNullOrEmpty(request.Data))
                {
                    return false;
                }

                var workflowTaskEventGrid = JsonConvert.DeserializeObject<EnterpriseStructureEventGridModel>(request.Data);
                if (workflowTaskEventGrid == null)
                {
                    return false;
                }

                if (workflowTaskEventGrid.EnterpriseType != null)
                {
                    HandleEnterPriseType(workflowTaskEventGrid.EnterpriseType);
                }

                if (workflowTaskEventGrid.Country != null)
                {
                    HandleCountry(workflowTaskEventGrid.Country);
                }

                if (workflowTaskEventGrid.Enterprise != null)
                {
                    HandleMdEnterprise(workflowTaskEventGrid.Enterprise);
                }

                return await unitOfWork.SaveChangesAsync() > 0;
            }
            catch
            {
                return false;
            }
        }

        private void HandleMdEnterprise(EnterpriseEventGridModel enterpriseEventGridModel)
        {
            try
            {
                LoggerHelper.WriteLog("Handle Enterprise From MyHsse Starting...!");

                var enterpriseType = unitOfWork.EnumerationItemRepository.GetQuery(true)
                    .FirstOrDefault(e => enterpriseEventGridModel.EnterpriseTypeId.HasValue && e.Id == enterpriseEventGridModel.EnterpriseTypeId.Value);

                var parentEnterprise = unitOfWork.MDEnterpriseRepository.GetQuery(true)
                    .FirstOrDefault(x => enterpriseEventGridModel.EnterpriseParentId.HasValue && x.Id == enterpriseEventGridModel.EnterpriseParentId.Value);

                if ((enterpriseEventGridModel.EnterpriseTypeId.HasValue && enterpriseType == null) ||
                    (enterpriseEventGridModel.EnterpriseParentId.HasValue && parentEnterprise == null) ||
                    (enterpriseEventGridModel.EnterpriseTypeId == null))
                {
                    LoggerHelper.WriteLog("Cannot find Enterprise Type or Parent Enterprise for Updating Enterprise from myHsse..!");
                }

                else
                {
                    var enterprise = unitOfWork.MDEnterpriseRepository.GetQuery(true).FirstOrDefault(x => x.Id == enterpriseEventGridModel.Id);

                    if (enterprise == null)
                    {
                        LoggerHelper.WriteLog("Create New Enterprise From MyHsse Starting...!");

                        #region Create new Enterprise

                        var newEnterprise = new Model.Entities.MDEnterprise
                        {
                            Id = enterpriseEventGridModel.Id,
                            Name = enterpriseEventGridModel.Name,
                            AcronymName = enterpriseEventGridModel.AcronymName,
                            Description = enterpriseEventGridModel.Description,
                            Order = enterpriseEventGridModel.Order,
                            EnterpriseTypeId = enterpriseEventGridModel.EnterpriseTypeId.Value,
                            EnterpriseParentId = enterpriseEventGridModel.EnterpriseParentId.HasValue ? enterpriseEventGridModel.EnterpriseParentId.Value : (Guid?)null,
                            CountryId = enterpriseEventGridModel.CountryId.HasValue ? enterpriseEventGridModel.CountryId.Value : (Guid?)null,
                            IsDomestic = enterpriseEventGridModel.IsDomestic,
                            IsActive = enterpriseEventGridModel.IsActive,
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

                        var enterpriseId = lstEnterprises.Where(t => t.Id == enterpriseEventGridModel.Id)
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

                        if (enterpriseEventGridModel.EnterpriseParentId != null
                            && enterpriseEventGridModel.EnterpriseParentId != enterprise.EnterpriseParentId)
                        {

                            var listChecklistEnterprise = checklistQuery
                                                            .Where(c => c.NewMdEnterpriseId == enterprise.Id).ToList();

                            foreach (var checklist in listChecklistEnterprise.Where(c => c.ParentEnterpriseChecklistId != null))
                            {

                                var parentChecklistEnterprise = checklistQuery
                                                           .FirstOrDefault(c => c.NewMdEnterpriseId == enterprise.EnterpriseParentId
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

                            unitOfWork.SaveChanges();

                        }

                        #endregion

                        LoggerHelper.WriteLog("Map Checklist For Updating Enterprise From MyHsse Stopped...!");

                        LoggerHelper.WriteLog("Map Activity For Updating Enterprise From MyHsse Starting...!");

                        #region MapMDActivity

                        if (enterpriseEventGridModel.EnterpriseParentId != null
                            && enterpriseEventGridModel.EnterpriseParentId != enterprise.EnterpriseParentId)
                        {

                            var listActivityEnterprise = activityQuery
                                                            .Where(a => a.MDEnterpriseId == enterprise.Id).ToList();

                            foreach (var activity in listActivityEnterprise.Where(c => c.ParentEnterpriseActivityId != null))
                            {

                                var parentActivityEnterprise = activityQuery
                                                           .FirstOrDefault(a => a.MDEnterpriseId == enterprise.EnterpriseParentId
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

                            unitOfWork.SaveChanges();

                        }

                        #endregion

                        LoggerHelper.WriteLog("Map Activity For Updating Enterprise From MyHsse Stopped...!");

                        LoggerHelper.WriteLog("Update Enterprise From MyHsse Starting...!");

                        #region Update Enterprise

                        if (enterpriseEventGridModel.EnterpriseParentId == Guid.Empty)
                            enterpriseEventGridModel.EnterpriseParentId = null;

                        enterprise.Name = enterpriseEventGridModel.Name;
                        enterprise.AcronymName = enterpriseEventGridModel.AcronymName;
                        enterprise.Description = enterpriseEventGridModel.Description;
                        enterprise.Order = enterpriseEventGridModel.Order;
                        enterprise.EnterpriseTypeId = enterpriseEventGridModel.EnterpriseTypeId.Value;
                        enterprise.EnterpriseParentId = enterpriseEventGridModel.EnterpriseParentId;
                        enterprise.CountryId = enterpriseEventGridModel.CountryId.HasValue ? enterpriseEventGridModel.CountryId.Value : (Guid?)null;
                        enterprise.IsDomestic = enterpriseEventGridModel.IsDomestic;
                        enterprise.IsActive = enterpriseEventGridModel.IsActive;
                        enterprise.UpdatedAt = DateTime.Now;
                        unitOfWork.MDEnterpriseRepository.Update(enterprise);
                        unitOfWork.SaveChanges();

                        #endregion

                        LoggerHelper.WriteLog("Update Enterprise From MyHsse Stopped...!");

                    }

                    LoggerHelper.WriteLog("Handle Enterprise From MyHsse Stopped!");
                }

            }
            catch (Exception ex)
            {
                LoggerHelper.WriteLog(ex.Message, ex);
            }
        }

        private void HandleEnterPriseType(EnterpriseTypeEventGridModel enterpriseTypeEventGridModel)
        {
            try
            {
                LoggerHelper.WriteLog("Handle Enterprise Type From MyHsse Starting...!");

                var enterpriseEnumeration = unitOfWork.EnumerationRepository.GetQuery()
                .Include(m => m.EnumerationItems)
                .FirstOrDefault(x => x.Name == EnumerationName.EnterpriseType);

                if (enterpriseEnumeration == null) return;

                var enterpriseType = unitOfWork.EnumerationItemRepository.GetQuery(true).FirstOrDefault(x => x.Id == enterpriseTypeEventGridModel.Id);

                if (enterpriseType == null)
                {
                    LoggerHelper.WriteLog("Create New Enterprise Type From MyHsse Starting...!");

                    #region Create new Enterprise Type

                    var newEnterpriseType = new Model.Entities.EnumerationItem
                    {
                        Id = enterpriseTypeEventGridModel.Id,
                        Name = enterpriseTypeEventGridModel.Name,
                        Description = enterpriseTypeEventGridModel.Description,
                        IsActive = enterpriseTypeEventGridModel.IsActive,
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

                    enterpriseType.Name = enterpriseTypeEventGridModel.Name;
                    enterpriseType.Description = enterpriseTypeEventGridModel.Description;
                    enterpriseType.IsActive = enterpriseTypeEventGridModel.IsActive;
                    enterpriseType.UpdatedAt = DateTime.Now;

                    unitOfWork.EnumerationItemRepository.Update(enterpriseType);

                    #endregion

                    LoggerHelper.WriteLog("Update Enterprise Type From MyHsse Stopped...!");

                }

                LoggerHelper.WriteLog("Handle Enterprise Type From MyHsse Stopped!");

            }

            catch (Exception ex)
            {
                LoggerHelper.WriteLog(ex.Message, ex);
            }
        }

        private void HandleCountry(CountryEventGridModel countryEventGridModel)
        {
            try
            {
                LoggerHelper.WriteLog("Handle Country From MyHsse Starting...!");

                var country = unitOfWork.CountryRepository.GetQuery(true).FirstOrDefault(x => x.Id == countryEventGridModel.Id);

                if (country == null)
                {
                    LoggerHelper.WriteLog("Create New Country From MyHsse Starting...!");

                    #region Create new Country

                    var newCountry = new Model.Entities.Country
                    {
                        Id = countryEventGridModel.Id,
                        Name = countryEventGridModel.Name,
                        Description = countryEventGridModel.Description,
                        IsActive = countryEventGridModel.IsActive,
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

                    country.Name = countryEventGridModel.Name;
                    country.Description = countryEventGridModel.Description;
                    country.IsActive = countryEventGridModel.IsActive;
                    country.UpdatedAt = DateTime.Now;

                    unitOfWork.CountryRepository.Update(country);

                    #endregion

                    LoggerHelper.WriteLog("Update New Country From MyHsse Stopped...!");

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
