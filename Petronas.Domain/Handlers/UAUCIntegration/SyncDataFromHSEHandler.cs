using Autofac;
using IP.Products.Model.UAUCIntegration;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Helpers;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUCIntegration
{
    public partial class SyncDataFromHseHandler : BaseHandler, ICommandHandler<UAUCIntegrationModel, List<IntegrationResponseModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly PetronasUserManager _userManager;
        private readonly PetronasRoleManager _roleManager;
        private readonly IComponentContext _componentContext;
        public SyncDataFromHseHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager, PetronasUserManager userManager,
            IComponentContext componentContext, PetronasRoleManager roleManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
            _componentContext = componentContext;
            _userManager = userManager;
            _roleManager = roleManager;
        }
        private List<SchedulerJob> ListUaucSchedulerJobs;



        public string HseApiUrl
        {
            get
            {
                return ConfigurationManager.AppSettings[Constant.Configuration.HseRootUrl] + "/api/UAUCIntegrationJob/";
            }
        }

        public async Task<List<IntegrationResponseModel>> ExecuteAsync(UAUCIntegrationModel request)
        {
            try
            {
                var result = true;
                var lstResponseStatus = new List<IntegrationResponseModel>();

                if (request.ListUserProfileIntegration.Count > 0)
                {
                    foreach (var userItem in request.ListUserProfileIntegration)
                    {
                        try
                        {
                            var userCheckName = userItem.UserName;
                            if (!userItem.IsNonAdUser)
                            {
                                userCheckName = StringFormatHelper.AddCredentialSource(userItem.UserName);
                            }

                            var existUser = await unitOfWork.UserRepository.GetQuery(true)
                                .AnyAsync(x => x.UserName == userCheckName);

                            if (existUser)
                            {
                                var sameUser = await unitOfWork.UserRepository.GetQuery(true)
                                    .Where(a => a.UserName == userCheckName)
                                    .Select(b => b.UpdatedAt).FirstOrDefaultAsync();

                                if (sameUser < userItem.UpdatedAt)
                                {
                                    result = await UpdateUserIntegrationProfile(userItem);

                                    if (result)
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(userItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Completed));
                                    }
                                    else
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(userItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Failed));
                                    }
                                }
                                else
                                {
                                    lstResponseStatus.Add(new IntegrationResponseModel(userItem.Id,
                                        Constant.UAUCSchedulerJobStatus.Completed, "Same updated time"));
                                }
                            }
                            else
                            {
                                result = await CreateUserIntegrationProfile(userItem);
                                if (result)
                                {
                                    lstResponseStatus.Add(new IntegrationResponseModel(userItem.Id,
                                        Constant.UAUCSchedulerJobStatus.Completed));
                                }
                                else
                                {
                                    lstResponseStatus.Add(new IntegrationResponseModel(userItem.Id,
                                        Constant.UAUCSchedulerJobStatus.Failed));
                                }
                            }


                        }
                        catch (Exception ex)
                        {
                            lstResponseStatus.Add(new IntegrationResponseModel(userItem.Id,
                                Constant.UAUCSchedulerJobStatus.Failed,
                                ex.InnerException != null ? ex.InnerException.Message : ex.Message));
                        }

                    }
                }

                // TODO: Add User Mapping Enterprise by UhseTenantId

                if (request.ListLocationTypeIntegration.Count > 0)
                {
                    foreach (var locationTypeItem in request.ListLocationTypeIntegration)
                    {
                        try
                        {
                            var isExsitLocationType = await unitOfWork.MDLocationTypeRepository.GetQuery(true)
                                .AnyAsync(lt => lt.Name == locationTypeItem.Name);
                            if (isExsitLocationType)
                            {
                                var sameLocationType = await unitOfWork.MDLocationTypeRepository.GetQuery()
                                    .Where(a => a.Id == locationTypeItem.Id)
                                    .Select(b => b.UpdatedAt).FirstOrDefaultAsync();
                                if (sameLocationType < locationTypeItem.UpdatedAt)
                                {
                                    result = await UpdateMdLocationType(locationTypeItem);
                                    if (result)
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(locationTypeItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Completed));
                                    }
                                    else
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(locationTypeItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Failed));
                                    }
                                }
                            }
                            else
                            {
                                result = await CreateMdLocationType(locationTypeItem);
                                if (result)
                                {
                                    lstResponseStatus.Add(new IntegrationResponseModel(locationTypeItem.Id,
                                        Constant.UAUCSchedulerJobStatus.Completed));
                                }
                                else
                                {
                                    lstResponseStatus.Add(new IntegrationResponseModel(locationTypeItem.Id,
                                        Constant.UAUCSchedulerJobStatus.Failed));
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            lstResponseStatus.Add(new IntegrationResponseModel(locationTypeItem.Id,
                                Constant.UAUCSchedulerJobStatus.Failed));
                        }

                    }
                }

                if (request.ListLocationIntegration.Count > 0)
                {
                    foreach (var locationItem in request.ListLocationIntegration)
                    {
                        try
                        {
                            var existLocation = await unitOfWork.MDLocationRepository.GetQuery(true)
                                .AnyAsync(a => a.Id == locationItem.Id);
                            if (existLocation)
                            {
                                var sameLocation = await unitOfWork.MDLocationRepository.GetQuery()
                                    .Where(a => a.Id == locationItem.Id).Select(b => b.UpdatedAt).FirstOrDefaultAsync();
                                if (sameLocation < locationItem.UpdatedAt)
                                {
                                    result = await UpdateMdLocation(locationItem);
                                    if (result)
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(locationItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Completed));
                                    }
                                    else
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(locationItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Failed));
                                    }
                                }
                            }
                            else
                            {
                                result = await CreateMdLocation(locationItem);
                                if (result)
                                {
                                    lstResponseStatus.Add(new IntegrationResponseModel(locationItem.Id,
                                        Constant.UAUCSchedulerJobStatus.Completed));
                                }
                                else
                                {
                                    lstResponseStatus.Add(new IntegrationResponseModel(locationItem.Id,
                                        Constant.UAUCSchedulerJobStatus.Failed));
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            lstResponseStatus.Add(new IntegrationResponseModel(locationItem.Id,
                                Constant.UAUCSchedulerJobStatus.Failed));
                        }

                    }
                }

                if (request.EndorserListLocationIntegration.Count > 0)
                {
                    var lstRoleIds =
                        unitOfWork.RoleRepository
                            .GetQuery(t =>
                                t.Name == Constant.UserRole.UAUCEndorser ||
                                t.Name == Constant.UserRole.UAUCResumptionAuthority).Select(t => t.Id).ToList();
                    if (lstRoleIds.Any())
                    {
                        foreach (var roleLocationItem in request.EndorserListLocationIntegration)
                        {
                            try
                            {
                                var mdEnterprise = await unitOfWork.MDEnterpriseRepository
                                    .GetQuery(t => t.UhseTenantId == roleLocationItem.TenantId).FirstOrDefaultAsync();
                                if (mdEnterprise != null)
                                {
                                    var endorser =
                                        await unitOfWork.UserRepository
                                            .GetQuery(t => t.UserName == roleLocationItem.UserName)
                                            .FirstOrDefaultAsync();
                                    if (endorser == null)
                                    {
                                        var userNamePetronas =
                                            StringFormatHelper.AddCredentialSource(roleLocationItem.UserName);
                                        endorser = await unitOfWork.UserRepository
                                            .GetQuery(t => t.UserName == userNamePetronas)
                                            .FirstOrDefaultAsync();

                                        if (endorser == null && roleLocationItem.UserId != Guid.Empty)
                                        {
                                            endorser = await unitOfWork.UserRepository.GetByIdAsync(roleLocationItem
                                                .UserId);
                                        }
                                    }

                                    if (endorser != null)
                                    {
                                        await UserHelper.AddRoleGroupPropertyUserMappingLocation(unitOfWork,
                                            roleLocationItem.RoleName, endorser.Id, mdEnterprise.Id,
                                            roleLocationItem.MdLocationId, true);
                                    }
                                }
                            }
                            catch (Exception exception)
                            {
                                lstResponseStatus.Add(new IntegrationResponseModel(roleLocationItem.Id,
                                    Constant.UAUCSchedulerJobStatus.Failed));
                            }
                        }

                        await unitOfWork.SaveChangesAsync();
                    }
                }

                // Check List
                if (request.ListCheckListIntegration.Count > 0)
                {
                    foreach (var checkListItem in request.ListCheckListIntegration)
                    {
                        try
                        {
                            var existChecklist = await unitOfWork.MDCheckListRepository.GetQuery(true)
                                .AnyAsync(a => a.Id == checkListItem.Id);
                            if (existChecklist)
                            {
                                var sameChecklist = await unitOfWork.MDCheckListRepository.GetQuery(true)
                                    .Where(a => a.Id == checkListItem.Id)
                                    .Select(b => b.UpdatedAt).FirstOrDefaultAsync();
                                if (sameChecklist < checkListItem.UpdatedAt)
                                {

                                    result = await UpdateChecklist(checkListItem);
                                    if (result)
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(checkListItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Completed));
                                    }
                                    else
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(checkListItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Failed));
                                    }
                                }

                            }
                            else
                            {
                                result = await CreateCheckList(checkListItem);
                                if (result)
                                {
                                    lstResponseStatus.Add(new IntegrationResponseModel(checkListItem.Id,
                                        Constant.UAUCSchedulerJobStatus.Completed));
                                }
                                else
                                {
                                    lstResponseStatus.Add(new IntegrationResponseModel(checkListItem.Id,
                                        Constant.UAUCSchedulerJobStatus.Failed));
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            lstResponseStatus.Add(new IntegrationResponseModel(checkListItem.Id,
                                Constant.UAUCSchedulerJobStatus.Failed));
                        }

                    }
                }

                // Activity
                if (request.ListActivityIntegration.Count > 0)
                {
                    foreach (var activityItem in request.ListActivityIntegration)
                    {
                        try
                        {
                            var existActivity = await unitOfWork.MDActivityRepository.GetQuery(true)
                                .AnyAsync(a => a.Name == activityItem.Name);
                            if (existActivity)
                            {
                                var sameActivity = await unitOfWork.MDActivityRepository.GetQuery(true)
                                    .Where(a => a.Name == activityItem.Name)
                                    .Select(b => b.UpdatedAt).FirstOrDefaultAsync();
                                if (sameActivity < activityItem.UpdatedAt)
                                {

                                    result = await UpdateActivity(activityItem);
                                    if (result)
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(activityItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Completed));
                                    }
                                    else
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(activityItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Failed));
                                    }
                                }

                            }
                            else
                            {
                                result = await CreateActivity(activityItem);
                                if (result)
                                {
                                    lstResponseStatus.Add(new IntegrationResponseModel(activityItem.Id,
                                        Constant.UAUCSchedulerJobStatus.Completed));
                                }
                                else
                                {
                                    lstResponseStatus.Add(new IntegrationResponseModel(activityItem.Id,
                                        Constant.UAUCSchedulerJobStatus.Failed));
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            lstResponseStatus.Add(new IntegrationResponseModel(activityItem.Id,
                                Constant.UAUCSchedulerJobStatus.Failed));
                        }

                    }
                }


                if (request.ListFindingCategoryIntegration.Count > 0)
                {
                    foreach (var findingCategory in request.ListFindingCategoryIntegration)
                    {
                        // Update to check by Name
                        try
                        {
                            var existFindingCategory = await unitOfWork.MDFindingCategoryRepository.GetQuery(true)
                                .AnyAsync(a => a.Name == findingCategory.Name);
                            if (existFindingCategory)
                            {
                                var sameFindingCategory = await unitOfWork.MDFindingCategoryRepository.GetQuery(true)
                                    .Where(a => a.Name == findingCategory.Name)
                                    .Select(b => b.UpdatedAt).FirstOrDefaultAsync();
                                if (sameFindingCategory < findingCategory.UpdatedAt)
                                {
                                    result = await UpdateFindingCategory(findingCategory);
                                    if (result)
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(findingCategory.Id,
                                            Constant.UAUCSchedulerJobStatus.Completed));
                                    }
                                    else
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(findingCategory.Id,
                                            Constant.UAUCSchedulerJobStatus.Failed));
                                    }
                                }
                            }
                            else
                            {
                                result = await CreateFindingCategory(findingCategory);
                                if (result)
                                {
                                    lstResponseStatus.Add(new IntegrationResponseModel(findingCategory.Id,
                                        Constant.UAUCSchedulerJobStatus.Completed));
                                }
                                else
                                {
                                    lstResponseStatus.Add(new IntegrationResponseModel(findingCategory.Id,
                                        Constant.UAUCSchedulerJobStatus.Failed));
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            lstResponseStatus.Add(new IntegrationResponseModel(findingCategory.Id,
                                Constant.UAUCSchedulerJobStatus.Failed));
                        }

                    }
                }

                if (request.ListPriorityIntegration.Count > 0)
                {
                    foreach (var priorityItem in request.ListPriorityIntegration)
                    {
                        // Update to check by Name
                        try
                        {
                            var existPriority = await unitOfWork.PriorityRepository.GetQuery()
                                .AnyAsync(a => a.Name == priorityItem.Name);
                            if (existPriority)
                            {
                                var samePriority = await unitOfWork.PriorityRepository.GetQuery()
                                    .Where(a => a.Id == priorityItem.Id)
                                    .Select(b => b.UpdatedAt).FirstOrDefaultAsync();
                                if (samePriority < priorityItem.UpdatedAt)
                                {
                                    result = await UpdatePriority(priorityItem);
                                    if (result)
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(priorityItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Completed));
                                    }
                                    else
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(priorityItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Failed));
                                    }
                                }
                            }
                            else
                            {
                                result = await CreatePriority(priorityItem);
                                if (result)
                                {
                                    lstResponseStatus.Add(new IntegrationResponseModel(priorityItem.Id,
                                        Constant.UAUCSchedulerJobStatus.Completed));
                                }
                                else
                                {
                                    lstResponseStatus.Add(new IntegrationResponseModel(priorityItem.Id,
                                        Constant.UAUCSchedulerJobStatus.Failed));
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            lstResponseStatus.Add(new IntegrationResponseModel(priorityItem.Id,
                                Constant.UAUCSchedulerJobStatus.Failed));
                        }

                    }
                }

                if (request.ListOtherObserverListIntegration.Count > 0)
                {
                    foreach (var otherObserverItem in request.ListOtherObserverListIntegration)
                    {
                        try
                        {
                            if (otherObserverItem.IsRegisterUser)
                            {
                                var ObserverUserName = StringFormatHelper.AddCredentialSource(otherObserverItem.UserName);
                                var user = await unitOfWork.UserRepository.GetQuery()
                                    .Where(a => a.UserName == ObserverUserName).FirstOrDefaultAsync();

                                if (user == null)
                                {
                                    user = await unitOfWork.UserRepository.GetQuery()
                                        .Where(a => a.UserName == otherObserverItem.UserName).FirstOrDefaultAsync();
                                }

                                if (user != null)
                                {
                                    otherObserverItem.UserName = user.UserName;

                                    var existOtherObserverPP = await unitOfWork.UAUCReportOtherObserverRepository.GetQuery()
                                        .AnyAsync(a => a.Id == otherObserverItem.Id);
                                    if (existOtherObserverPP)
                                    {
                                        var sameOtherObserverPP = await unitOfWork.UAUCReportOtherObserverRepository
                                            .GetQuery()
                                            .Where(a => a.Id == otherObserverItem.Id)
                                            .Select(b => b.UpdatedAt).FirstOrDefaultAsync();
                                        if (sameOtherObserverPP < otherObserverItem.UpdatedAt)
                                        {
                                            result = await UpdateUaucReportOtherObserver(otherObserverItem);
                                            if (result)
                                            {
                                                lstResponseStatus.Add(new IntegrationResponseModel(otherObserverItem.Id,
                                                    Constant.UAUCSchedulerJobStatus.Completed));
                                            }
                                            else
                                            {
                                                lstResponseStatus.Add(new IntegrationResponseModel(otherObserverItem.Id,
                                                    Constant.UAUCSchedulerJobStatus.Failed));
                                            }
                                        }
                                    }
                                    else
                                    {
                                        result = await CreateUaucReportOtherObserver(otherObserverItem);
                                        if (result)
                                        {
                                            lstResponseStatus.Add(new IntegrationResponseModel(otherObserverItem.Id,
                                                Constant.UAUCSchedulerJobStatus.Completed));
                                        }
                                        else
                                        {
                                            lstResponseStatus.Add(new IntegrationResponseModel(otherObserverItem.Id,
                                                Constant.UAUCSchedulerJobStatus.Failed));
                                        }
                                    }
                                }
                            }
                            else
                            {
                                var existOtherObserverText = await unitOfWork.UAUCReportOtherObserverRepository.GetQuery()
                                       .AnyAsync(a => a.Id == otherObserverItem.Id);
                                if (existOtherObserverText)
                                {
                                    var sameOtherObserverText = await unitOfWork.UAUCReportOtherObserverRepository
                                        .GetQuery()
                                        .Where(a => a.Id == otherObserverItem.Id)
                                        .Select(b => b.UpdatedAt).FirstOrDefaultAsync();
                                    if (sameOtherObserverText < otherObserverItem.UpdatedAt)
                                    {
                                        result = await UpdateUaucReportOtherObserver(otherObserverItem);
                                        if (result)
                                        {
                                            lstResponseStatus.Add(new IntegrationResponseModel(otherObserverItem.Id,
                                                Constant.UAUCSchedulerJobStatus.Completed));
                                        }
                                        else
                                        {
                                            lstResponseStatus.Add(new IntegrationResponseModel(otherObserverItem.Id,
                                                Constant.UAUCSchedulerJobStatus.Failed));
                                        }
                                    }
                                }
                                else
                                {
                                    result = await CreateUaucReportOtherObserver(otherObserverItem);
                                    if (result)
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(otherObserverItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Completed));
                                    }
                                    else
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(otherObserverItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Failed));
                                    }
                                }
                            }

                        }
                        catch (Exception e)
                        {
                            lstResponseStatus.Add(new IntegrationResponseModel(otherObserverItem.Id,
                                Constant.UAUCSchedulerJobStatus.Failed));
                        }

                    }
                }

                if (request.ListOtherEndorserListIntegration.Count > 0)
                {
                    foreach (var otherEndorserItem in request.ListOtherEndorserListIntegration)
                    {
                        try
                        {

                            var endorserUserName = StringFormatHelper.AddCredentialSource(otherEndorserItem.UserName);
                            var user = await unitOfWork.UserRepository.GetQuery()
                                .Where(a => a.UserName == endorserUserName).FirstOrDefaultAsync();

                            if (user == null)
                            {
                                user = await unitOfWork.UserRepository.GetQuery()
                                    .Where(a => a.UserName == otherEndorserItem.UserName).FirstOrDefaultAsync();
                            }

                            if (user != null)
                            {
                                otherEndorserItem.UserName = user.UserName;

                                var existOtherEndorser = await unitOfWork.UAUCReportOtherEndorserRepository.GetQuery()
                                    .AnyAsync(a => a.Id == otherEndorserItem.Id);
                                if (existOtherEndorser)
                                {
                                    var sameOtherEndorser = await unitOfWork.UAUCReportOtherEndorserRepository
                                        .GetQuery()
                                        .Where(a => a.Id == otherEndorserItem.Id)
                                        .Select(b => b.UpdatedAt).FirstOrDefaultAsync();
                                    if (sameOtherEndorser < otherEndorserItem.UpdatedAt)
                                    {
                                        result = await UpdateUaucReportOtherEndorser(otherEndorserItem);
                                        if (result)
                                        {
                                            lstResponseStatus.Add(new IntegrationResponseModel(otherEndorserItem.Id,
                                                Constant.UAUCSchedulerJobStatus.Completed));
                                        }
                                        else
                                        {
                                            lstResponseStatus.Add(new IntegrationResponseModel(otherEndorserItem.Id,
                                                Constant.UAUCSchedulerJobStatus.Failed));
                                        }
                                    }
                                }
                                else
                                {
                                    result = await CreateUaucReportOtherEndorser(otherEndorserItem);
                                    if (result)
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(otherEndorserItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Completed));
                                    }
                                    else
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(otherEndorserItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Failed));
                                    }
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            lstResponseStatus.Add(new IntegrationResponseModel(otherEndorserItem.Id,
                                Constant.UAUCSchedulerJobStatus.Failed));
                        }

                    }
                }

                if (request.ListOtherResumptionAuthorityListIntegration.Count > 0)
                {
                    foreach (var otherResumptionAuthorityItem in request.ListOtherResumptionAuthorityListIntegration)
                    {
                        try
                        {

                            var resumptionAuthorityUserName = StringFormatHelper.AddCredentialSource(otherResumptionAuthorityItem.UserName);
                            var user = await unitOfWork.UserRepository.GetQuery()
                                .Where(a => a.UserName == resumptionAuthorityUserName).FirstOrDefaultAsync();

                            if (user == null)
                            {
                                user = await unitOfWork.UserRepository.GetQuery()
                                    .Where(a => a.UserName == otherResumptionAuthorityItem.UserName).FirstOrDefaultAsync();
                            }

                            if (user != null)
                            {
                                otherResumptionAuthorityItem.UserName = user.UserName;

                                var existOtherResumptionAuthority = await unitOfWork.UAUCReportOtherResumptionAuthorityRepository.GetQuery()
                                    .AnyAsync(a => a.Id == otherResumptionAuthorityItem.Id);
                                if (existOtherResumptionAuthority)
                                {
                                    var sameOtherResumptionAuthority = await unitOfWork.UAUCReportOtherResumptionAuthorityRepository
                                        .GetQuery()
                                        .Where(a => a.Id == otherResumptionAuthorityItem.Id)
                                        .Select(b => b.UpdatedAt).FirstOrDefaultAsync();
                                    if (sameOtherResumptionAuthority < otherResumptionAuthorityItem.UpdatedAt)
                                    {
                                        result = await UpdateUaucReportOtherResumptionAuthority(otherResumptionAuthorityItem);
                                        if (result)
                                        {
                                            lstResponseStatus.Add(new IntegrationResponseModel(otherResumptionAuthorityItem.Id,
                                                Constant.UAUCSchedulerJobStatus.Completed));
                                        }
                                        else
                                        {
                                            lstResponseStatus.Add(new IntegrationResponseModel(otherResumptionAuthorityItem.Id,
                                                Constant.UAUCSchedulerJobStatus.Failed));
                                        }
                                    }
                                }
                                else
                                {
                                    result = await CreateUaucReportOtherResumptionAuthority(otherResumptionAuthorityItem);
                                    if (result)
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(otherResumptionAuthorityItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Completed));
                                    }
                                    else
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(otherResumptionAuthorityItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Failed));
                                    }
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            lstResponseStatus.Add(new IntegrationResponseModel(otherResumptionAuthorityItem.Id,
                                Constant.UAUCSchedulerJobStatus.Failed));
                        }

                    }
                }

                if (request.ListActionItemOtherActionPartyIntegration.Count > 0)
                {
                    foreach (var otherActionPartyItem in request.ListActionItemOtherActionPartyIntegration)
                    {
                        try
                        {

                            var otherActionPartyUserName = StringFormatHelper.AddCredentialSource(otherActionPartyItem.UserName);
                            var user = await unitOfWork.UserRepository.GetQuery()
                                .Where(a => a.UserName == otherActionPartyUserName).FirstOrDefaultAsync();

                            if (user == null)
                            {
                                user = await unitOfWork.UserRepository.GetQuery()
                                    .Where(a => a.UserName == otherActionPartyItem.UserName).FirstOrDefaultAsync();
                            }

                            if (user != null)
                            {
                                otherActionPartyItem.UserName = user.UserName;

                                var existOtherActionParty = await unitOfWork.ActionItemOtherActionPartyRepository.GetQuery()
                                    .AnyAsync(a => a.Id == otherActionPartyItem.Id);
                                if (existOtherActionParty)
                                {
                                    var sameOtherActionParty = await unitOfWork.ActionItemOtherActionPartyRepository
                                        .GetQuery()
                                        .Where(a => a.Id == otherActionPartyItem.Id)
                                        .Select(b => b.UpdatedAt).FirstOrDefaultAsync();
                                    if (sameOtherActionParty < otherActionPartyItem.UpdatedAt)
                                    {
                                        result = await UpdateOtherActionParty(otherActionPartyItem);
                                        if (result)
                                        {
                                            lstResponseStatus.Add(new IntegrationResponseModel(otherActionPartyItem.Id,
                                                Constant.UAUCSchedulerJobStatus.Completed));
                                        }
                                        else
                                        {
                                            lstResponseStatus.Add(new IntegrationResponseModel(otherActionPartyItem.Id,
                                                Constant.UAUCSchedulerJobStatus.Failed));
                                        }
                                    }
                                }
                                else
                                {
                                    result = await CreateOtherActionParty(otherActionPartyItem);
                                    if (result)
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(otherActionPartyItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Completed));
                                    }
                                    else
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(otherActionPartyItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Failed));
                                    }
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            lstResponseStatus.Add(new IntegrationResponseModel(otherActionPartyItem.Id,
                                Constant.UAUCSchedulerJobStatus.Failed));
                        }

                    }
                }

                if (request.ListActionVerifiersIntegration.Count > 0)
                {
                    foreach (var actionVerifiersItem in request.ListActionVerifiersIntegration)
                    {
                        try
                        {

                            var actionVerifiersUserName = StringFormatHelper.AddCredentialSource(actionVerifiersItem.UserName);
                            var user = await unitOfWork.UserRepository.GetQuery()
                                .Where(a => a.UserName == actionVerifiersUserName).FirstOrDefaultAsync();

                            if (user == null)
                            {
                                user = await unitOfWork.UserRepository.GetQuery()
                                    .Where(a => a.UserName == actionVerifiersItem.UserName).FirstOrDefaultAsync();
                            }

                            if (user != null)
                            {
                                actionVerifiersItem.UserName = user.UserName;

                                var existactionVerifiers = await unitOfWork.ActionVerifierRepository.GetQuery()
                                    .AnyAsync(a => a.Id == actionVerifiersItem.Id);
                                if (existactionVerifiers)
                                {
                                    var sameActionVerifiers = await unitOfWork.ActionVerifierRepository
                                        .GetQuery()
                                        .Where(a => a.Id == actionVerifiersItem.Id)
                                        .Select(b => b.UpdatedAt).FirstOrDefaultAsync();
                                    if (sameActionVerifiers < actionVerifiersItem.UpdatedAt)
                                    {
                                        result = await UpdateActionVerifiers(actionVerifiersItem);
                                        if (result)
                                        {
                                            lstResponseStatus.Add(new IntegrationResponseModel(actionVerifiersItem.Id,
                                                Constant.UAUCSchedulerJobStatus.Completed));
                                        }
                                        else
                                        {
                                            lstResponseStatus.Add(new IntegrationResponseModel(actionVerifiersItem.Id,
                                                Constant.UAUCSchedulerJobStatus.Failed));
                                        }
                                    }
                                }
                                else
                                {
                                    result = await CreateActionVerifiers(actionVerifiersItem);
                                    if (result)
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(actionVerifiersItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Completed));
                                    }
                                    else
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(actionVerifiersItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Failed));
                                    }
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            lstResponseStatus.Add(new IntegrationResponseModel(actionVerifiersItem.Id,
                                Constant.UAUCSchedulerJobStatus.Failed));
                        }

                    }
                }

                if (request.ListOrganizationIntegraion.Count > 0)
                {
                    foreach (var organizationItem in request.ListOrganizationIntegraion)
                    {
                        try
                        {
                            var isExsitOrganization = await unitOfWork.MDOrganizationRepository.GetQuery(true)
                                .AnyAsync(lt => lt.Name == organizationItem.Name);
                            if (isExsitOrganization)
                            {
                                var sameOrganization = await unitOfWork.MDOrganizationRepository.GetQuery()
                                    .Where(a => a.Id == organizationItem.Id)
                                    .Select(b => b.UpdatedAt).FirstOrDefaultAsync();
                                if (sameOrganization < organizationItem.UpdatedAt)
                                {
                                    result = await UpdateOrganization(organizationItem);
                                    if (result)
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(organizationItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Completed));
                                    }
                                    else
                                    {
                                        lstResponseStatus.Add(new IntegrationResponseModel(organizationItem.Id,
                                            Constant.UAUCSchedulerJobStatus.Failed));
                                    }
                                }
                            }
                            else
                            {
                                result = await CreateOrganization(organizationItem);
                                if (result)
                                {
                                    lstResponseStatus.Add(new IntegrationResponseModel(organizationItem.Id,
                                        Constant.UAUCSchedulerJobStatus.Completed));
                                }
                                else
                                {
                                    lstResponseStatus.Add(new IntegrationResponseModel(organizationItem.Id,
                                        Constant.UAUCSchedulerJobStatus.Failed));
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            lstResponseStatus.Add(new IntegrationResponseModel(organizationItem.Id,
                                Constant.UAUCSchedulerJobStatus.Failed));
                        }
                    }
                }

                #region Merge data UAUC report

                await MergeDataUauc(request, lstResponseStatus);

                #endregion

                #region Merge data Finding

                await MergeDataFinding(request,
                    lstResponseStatus);

                #endregion

                #region Merge data Action Item

                await MergeDataActionItem(request,
                    lstResponseStatus);

                #endregion


                return lstResponseStatus;
            }
            catch (Exception ex)
            {
                return new List<IntegrationResponseModel>()
                {
                    new IntegrationResponseModel(Guid.NewGuid(), "Error", ex.InnerException != null
                        ? (ex.InnerException.InnerException != null
                            ? ex.InnerException.InnerException.Message
                            : ex.InnerException.Message)
                        : ex.Message)
                };
            }
        }
    }
}
