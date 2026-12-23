using AutoMapper;
using IP.Products.Model.UAUCIntegration;
using Newtonsoft.Json;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.UAUCIntegration;
using Petronas.Domain.Helpers;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using static Petronas.Core.Common.Constant;

namespace Petronas.Domain.Handlers.UAUCIntegration
{
    public partial class SyncDataToHseHandler : BaseHandler, ICommandHandler<SyncDataToUhseCommand, bool>
    {
        public Dictionary<Guid, List<Guid>> DicIntegrationIds;
        public List<SchedulerJob> ListUaucSchedulerJobs;
        public List<Guid> UhseEnterpriseIds;
        public Dictionary<Guid, Guid> UhseEnterprises;

        public string HseApiUrl => ConfigurationManager.AppSettings[Constant.Configuration.HseRootUrl] + "/api/UAUCIntegrationJob/";

        public SyncDataToHseHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(SyncDataToUhseCommand command)
        {
            await GetDataFromUaucToHse();
            return true;
        }

        private async Task GetDataFromUaucToHse()
        {
            var dateTimeNow = DateTime.Now;

            UhseEnterprises = unitOfWork.MDEnterpriseRepository.GetQuery(t => t.UhseTenantId != Guid.Empty)
                .Select(t => new { t.Id, t.UhseTenantId }).ToList().ToDictionary(t => t.Id, t => t.UhseTenantId);
            UhseEnterpriseIds = UhseEnterprises.Select(t => t.Key).ToList();
            var lstUaucJobQuery = unitOfWork.SchedulerJobRepository.GetQuery(t =>
                (t.Status == Constant.SchedulerStatus.Init || (t.Status == SchedulerStatus.Retry &&
                                                               (!t.RetryCount.HasValue || t.RetryCount <= 3) &&
                                                               (!t.RetryTime.HasValue || t.RetryTime < dateTimeNow)))
                && t.RecordType == Constant.TableNameSchedulerJob.UAUCReport);

            var lstUaucIntegrations =
                await lstUaucJobQuery.OrderBy(t => t.InsertedAt).Take(20).ToListAsync();

            var lstOtherIntegrations = await unitOfWork.SchedulerJobRepository.GetQuery(t =>
                    (t.Status == Constant.SchedulerStatus.Init || (t.Status == SchedulerStatus.Retry &&
                                                                   (!t.RetryCount.HasValue || t.RetryCount <= 3) &&
                                                                   (!t.RetryTime.HasValue ||
                                                                    t.RetryTime < DateTime.Now))) &&
                    t.RecordType != Constant.TableNameSchedulerJob.UAUCReport &&
                    t.RecordType != Constant.TableNameSchedulerJob.Attachment).Take(15)
                .ToListAsync();



            lstUaucIntegrations.AddRange(lstOtherIntegrations);

            foreach (var job in lstUaucIntegrations)
            {
                job.Status = UAUCSchedulerJobStatus.InProgress;
                job.UpdatedAt = DateTime.Now;
                unitOfWork.SchedulerJobRepository.Update(job);
            }

            await unitOfWork.SaveChangesAsync();

            string upstream =
                string.IsNullOrEmpty(Convert.ToString(ConfigurationManager.AppSettings["EnterpriseUpstream"]))
                    ? "Upstream"
                    : Convert.ToString(ConfigurationManager.AppSettings["EnterpriseUpstream"]);
            var opuUpstreamIds = EnterpriseHelper.GetListEnterpriseIdByEnterpriseNameParent(unitOfWork, upstream);

            ListUaucSchedulerJobs = lstUaucIntegrations;

            DicIntegrationIds = lstUaucIntegrations.GroupBy(t => t.RecordId)
                .ToDictionary(t => t.Key, t => t.Select(m => m.Id).ToList());

            var lstUserIds = lstUaucIntegrations.Select(t => t.InsertedById).ToList();

            var dicUsers = unitOfWork.UserRepository.GetQuery().Where(t => lstUserIds.Contains(t.Id)).Select(
                t => new
                {
                    t.Id,
                    t.UserName,
                }).AsEnumerable().ToDictionary(t => t.Id, t => t.UserName);

            var recordTypes = lstUaucIntegrations.Select(t => t.RecordType).Distinct().ToList();

            foreach (var recordType in recordTypes)
            {
                try
                {

                    switch (recordType)
                    {
                        case "Location":

                            await SyncLocation(lstUaucIntegrations, recordType, dicUsers);

                            break;


                        case "UAUCCheckList":

                            await SyncChecklist(lstUaucIntegrations, recordType, dicUsers);

                            break;

                        case "Activity":

                            var activitySchedulerJobs = lstUaucIntegrations
                                .Where(clsj => clsj.RecordType == recordType).ToList();

                            foreach (var activitySchedulerJob in activitySchedulerJobs)
                            {
                                if (activitySchedulerJob.RecordAction.Equals(Constant.IntegrationRecordAction.Create))
                                {
                                    var activitySchedulerJobId = activitySchedulerJob.RecordId;

                                    var activity =
                                        unitOfWork.MDActivityRepository.GetQuery(true)
                                            .Where(cl => activitySchedulerJobId.Equals(cl.Id)).FirstOrDefault();

                                    var tenantIds = unitOfWork.MDEnterpriseRepository.GetQuery()
                                        .Where(c => c.Id == activity.MDEnterpriseId && opuUpstreamIds.Contains(c.Id))
                                        .Select(d => d.UhseTenantId).ToList();

                                    foreach (var tenantId in tenantIds.Where(c => c != Guid.Empty))
                                    {

                                        ActivityIntegrationViewModel activityIntegration =
                                            Mapper.Map<MDActivity, ActivityIntegrationViewModel>(activity);


                                        activityIntegration.TenantId = tenantId;
                                        UpdateModel(activityIntegration, dicUsers);
                                        UpdateRecordAction(activityIntegration);
                                        var url = ConfigurationManager.AppSettings.Get(Constant.SchedulerJobConstants
                                            .SchedulerApplicationRoot) + Constant.ApiSyncData.Activity;

                                        var param = JsonConvert.SerializeObject(activityIntegration);
                                        var response = await PostAsync(url, param);
                                        UpdateUaucLog(activity.Id, response.IsSuccessStatusCode);
                                    }

                                }
                                else
                                {
                                    var checkListSchedulerJobId = activitySchedulerJob.RecordId;


                                    var activity =
                                        unitOfWork.MDActivityRepository.GetQuery(true)
                                            .Where(cl => checkListSchedulerJobId.Equals(cl.Id)).FirstOrDefault();

                                    var tenantIds = unitOfWork.MDEnterpriseRepository.GetQuery()
                                        .Where(c => c.Id == activity.MDEnterpriseId && opuUpstreamIds.Contains(c.Id))
                                        .Select(d => d.UhseTenantId).ToList();

                                    foreach (var tenantId in tenantIds.Where(c => c != Guid.Empty))
                                    {

                                        ActivityIntegrationViewModel activityIntegration =
                                            Mapper.Map<MDActivity, ActivityIntegrationViewModel>(activity);
                                        if (activity.IsActive)
                                        {
                                            activityIntegration.IsActive = true;
                                        }
                                        else
                                        {
                                            activityIntegration.IsActive = false;
                                        }

                                        activityIntegration.Description = activity.Description;
                                        activityIntegration.TenantId = tenantId;
                                        UpdateModel(activityIntegration, dicUsers);
                                        UpdateRecordAction(activityIntegration);
                                        var url = ConfigurationManager.AppSettings.Get(Constant.SchedulerJobConstants
                                            .SchedulerApplicationRoot) + Constant.ApiSyncData.Activity;

                                        var param = JsonConvert.SerializeObject(activityIntegration);
                                        var response = await PostAsync(url, param);
                                        UpdateUaucLog(activity.Id, response.IsSuccessStatusCode);
                                    }

                                }
                            }


                            break;

                        case "MDSWACategory":

                            var swaCategorySchedulerJobs = lstUaucIntegrations
                                .Where(swacj => swacj.RecordType == recordType).Select(swa => swa.RecordId)
                                .ToList();

                            var swaCategorys = unitOfWork.MDSWACategoryRepository.GetQuery(true)
                                .Where(swa => swaCategorySchedulerJobs.Contains(swa.Id)).ToList();

                            foreach (var swaCategory in swaCategorys)
                            {

                                SWACategoryIntegrationModel swaCategoryIntegration =
                                    Mapper.Map<MDSWACategory, SWACategoryIntegrationModel>(swaCategory);
                                UpdateModel(swaCategoryIntegration, dicUsers);
                                UpdateRecordAction(swaCategoryIntegration);
                                var url = ConfigurationManager.AppSettings.Get(Constant.SchedulerJobConstants
                                    .SchedulerApplicationRoot) + Constant.ApiSyncData.SwaCategory;

                                var param = JsonConvert.SerializeObject(swaCategoryIntegration);
                                var response = await PostAsync(url, param);
                                UpdateUaucLog(swaCategory.Id, response.IsSuccessStatusCode);
                            }

                            break;

                        case "Finding":

                            await SyncFinding(lstUaucIntegrations);

                            break;

                        case "ActionItem":

                            await SyncActionItem(lstUaucIntegrations);

                            break;

                        case "ActionItemOtherActionParty":

                            var actionItemOtherActionpartySchedulerJobs = lstUaucIntegrations
                                .Where(acts => acts.RecordType == recordType).Select(act => act.RecordId).ToList();

                            var actionItemOtherActionParties = unitOfWork.ActionItemOtherActionPartyRepository
                                .GetQuery().Where(act => actionItemOtherActionpartySchedulerJobs.Contains(act.Id))
                                .ToList();


                            foreach (var actionItemOtherActionParty in actionItemOtherActionParties)
                            {
                                ActionItemOtherActionPartyIntegrationModel actionItemOtherActionPartyIntegration =
                                    Mapper
                                        .Map<ActionItemOtherActionParty, ActionItemOtherActionPartyIntegrationModel
                                        >(actionItemOtherActionParty);
                                UpdateModel(actionItemOtherActionPartyIntegration, dicUsers);
                                UpdateRecordAction(actionItemOtherActionPartyIntegration);
                                var url = ConfigurationManager.AppSettings.Get(Constant.SchedulerJobConstants
                                              .SchedulerApplicationRoot) +
                                          Constant.ApiSyncData.ActionItemOtherActionParty;

                                var param = JsonConvert.SerializeObject(actionItemOtherActionPartyIntegration);
                                var response = await PostAsync(url, param);
                                UpdateUaucLog(actionItemOtherActionParty.Id, response.IsSuccessStatusCode);
                            }

                            break;

                        case "ActionVerifiers":

                            var actionVerifiersSchedulerJobs = lstUaucIntegrations
                                .Where(actv => actv.RecordType == recordType).Select(av => av.RecordId).ToList();

                            var actionVerifiers = unitOfWork.ActionVerifierRepository.GetQuery()
                                .Where(av => actionVerifiersSchedulerJobs.Contains(av.Id)).ToList();


                            foreach (var actionVerifier in actionVerifiers)
                            {
                                ActionVerifiersIntegrationModel actionVerifiersIntegration =
                                    Mapper.Map<ActionVerifier, ActionVerifiersIntegrationModel>(actionVerifier);
                                UpdateModel(actionVerifiersIntegration, dicUsers);
                                UpdateRecordAction(actionVerifiersIntegration);
                                var url = ConfigurationManager.AppSettings.Get(Constant.SchedulerJobConstants
                                    .SchedulerApplicationRoot) + Constant.ApiSyncData.ActionVerifier;

                                var param = JsonConvert.SerializeObject(actionVerifiersIntegration);
                                var response = await PostAsync(url, param);
                                UpdateUaucLog(actionVerifier.Id, response.IsSuccessStatusCode);
                            }

                            break;

                        case "UAUCReport":
                            await SyncUaucReport(lstUaucIntegrations);
                            break;

                        //case "UserProfile":

                        //    var userProfileSchedulerJobs = lstUaucSchedulerJobs
                        //        .Where(ups => ups.RecordType == recordType).Select(up => up.RecordId).ToList();

                        //    var userProfiles = unitOfWork.UserRepository.GetQuery(true)
                        //        .Where(up => userProfileSchedulerJobs.Contains(up.Id)).ToList();

                        //    foreach (var userProfile in userProfiles)
                        //    {
                        //        var tenantIds = userProfile.MDEnterpriseUserMappings.Where(c => opuUpstreamIds.Contains(c.MDEnterpriseId))
                        //            .Select(c => c.MDEnterprise.UhseTenantId).AsEnumerable().Distinct();

                        //        var roleIds = userProfile.Roles.Select(d => d.RoleId).ToList();

                        //        var lstRoleName = unitOfWork.RoleRepository.GetQuery()
                        //            .Where(e => roleIds.Contains(e.Id)).Select(f => f.Name).ToList();

                        //        if (lstRoleName.Any() && lstRoleName.Contains(Constant.UserRole.UAUCDueDateExtensionApprover))
                        //        {
                        //            lstRoleName = lstRoleName.Select(s =>
                        //                s.Replace(Constant.UserRole.UAUCDueDateExtensionApprover,
                        //                    Constant.UserRole.UAUCHSEManager)).ToList();
                        //        }

                        //        string superiorLevel1Name = string.Empty;

                        //        if (userProfile.SuperiorLevel1.HasValue)
                        //        {
                        //            var superiorLevel1 = unitOfWork.UserRepository.GetById(userProfile.SuperiorLevel1.Value);
                        //            if (superiorLevel1 != null)
                        //            {
                        //                if (superiorLevel1.UserName.Contains("PETRONAS"))
                        //                {
                        //                    superiorLevel1Name =
                        //                        UserHelper.RemoveCredentialSource(superiorLevel1.UserName);
                        //                }
                        //                else
                        //                {
                        //                    superiorLevel1Name = superiorLevel1.UserName;
                        //                }
                        //            }
                        //        }

                        //        foreach (var tenantId in tenantIds.Where(c => c != Guid.Empty))
                        //        {
                        //            UserProfileIntegrationModel userProfileIntegration =
                        //                Mapper.Map<ApplicationUser, UserProfileIntegrationModel>(userProfile);
                        //            userProfileIntegration.TenantId = tenantId;
                        //            userProfileIntegration.RolesName = lstRoleName;
                        //            userProfileIntegration.SuperiorLevel1 = superiorLevel1Name;
                        //            if (userProfileIntegration.UserName.Contains("PETRONAS"))
                        //            {
                        //                userProfileIntegration.UserName =
                        //                    UserHelper.RemoveCredentialSource(userProfile.UserName);
                        //                userProfileIntegration.UserType = Constant.UserType.Internal;
                        //                userProfileIntegration.IsNonAdUser = false;
                        //            }
                        //            else
                        //            {
                        //                userProfileIntegration.UserType = Constant.UserType.Contractor;
                        //                userProfileIntegration.IsNonAdUser = true;
                        //                userProfileIntegration.Password = Constant.DefaultPassword;
                        //            }

                        //            UpdateModel(userProfileIntegration, dicUsers);
                        //            UpdateRecordAction(userProfileIntegration);
                        //            var url = ConfigurationManager.AppSettings.Get(Constant.SchedulerJobConstants
                        //                          .SchedulerApplicationRoot) + Constant.ApiSyncData.UserProfile;

                        //            var param = JsonConvert.SerializeObject(userProfileIntegration);
                        //            var response = Post(url, param);
                        //            UpdateUaucLog(userProfile.Id, response.IsSuccessStatusCode);
                        //        }

                        //    }

                        //    break;

                        case Constant.TableNameSchedulerJob.RoleGroupPropertyUserMapping:
                            try
                            {
                                var recordIds = lstUaucIntegrations
                                    .Where(ups => ups.RecordType == recordType).Select(up => up.RecordId).ToList();
                                //await CancelIntegration(recordIds);

                                var roleGroupUsers = unitOfWork.RoleGroupPropertyUserMappingRepository
                                    .GetQueryWithDeleted()
                                    .Where(up => recordIds.Contains(up.Id)).Select(t => new
                                    {
                                        t.Id,
                                        t.User.UserName,
                                        t.RoleGroupProperty.MDEnterpriseId,
                                        t.RoleGroupProperty.MDLocationId,
                                        RoleName = t.RoleGroupProperty.Role.Name,
                                        t.IsDeleted
                                    }).ToList();

                                await CancelIntegration(roleGroupUsers.Where(t => !t.MDEnterpriseId.HasValue || !UhseEnterpriseIds.Contains(t.MDEnterpriseId.Value)).Select(t => t.Id).ToList());

                                roleGroupUsers = roleGroupUsers.Where(t => t.MDEnterpriseId.HasValue && UhseEnterpriseIds.Contains(t.MDEnterpriseId.Value)).ToList();

                                foreach (var roleGroupUser in roleGroupUsers)
                                {
                                    try
                                    {

                                        var roleGroupUserModel = new EndorserListLocationIntegrationModel();
                                        roleGroupUserModel.UserName =
                                            roleGroupUser.UserName.Contains(Constant.DefaultCredentialSource)
                                                ? StringFormatHelper.RemoveTenant(roleGroupUser.UserName)
                                                : roleGroupUser.UserName;
                                        if (roleGroupUser.MDLocationId.HasValue)
                                        {
                                            roleGroupUserModel.MdLocationId = roleGroupUser.MDLocationId.Value;
                                        }

                                        roleGroupUserModel.TenantId =
                                            UhseEnterprises[roleGroupUser.MDEnterpriseId.Value];
                                        roleGroupUserModel.RoleName = roleGroupUser.RoleName;

                                        var url = ConfigurationManager.AppSettings.Get(Constant
                                                      .SchedulerJobConstants
                                                      .SchedulerApplicationRoot) +
                                                  Constant.ApiSyncData.EndorserList;

                                        var param = JsonConvert.SerializeObject(roleGroupUserModel);
                                        var response = await PostAsync(url, param);
                                        UpdateUaucLog(roleGroupUser.Id, response.IsSuccessStatusCode);

                                    }
                                    catch (Exception ex)
                                    {
                                        UpdateUaucLog(roleGroupUser.Id, false, ex);
                                    }

                                }
                            }
                            catch (Exception ex)
                            {
                            }

                            break;

                        case Constant.TableNameSchedulerJob.Organization:
                            var organizationSchedulerJobs = lstUaucIntegrations
                                .Where(urs => urs.RecordType == recordType).Select(ur => ur.RecordId).ToList();
                            await CancelIntegration(organizationSchedulerJobs);
                            //var organizations = unitOfWork.MDOrganizationRepository.GetQuery()
                            //    .Where(ur => organizationSchedulerJobs.Contains(ur.Id)).ToList();


                            //foreach (var organization in organizations)
                            //{
                            //    OrganizationIntegrationModel organizationIntegration =
                            //        Mapper.Map<MDOrganization, OrganizationIntegrationModel>(organization);

                            //    var tenantId = unitOfWork.MDEnterpriseRepository.GetQuery()
                            //        .Where(e => e.Id == organization.MDEnterpriseId && opuUpstreamIds.Contains(e.Id))
                            //        .Select(e => e.UhseTenantId).FirstOrDefault();

                            //    organizationIntegration.TenantId = tenantId;

                            //    UpdateModel(organizationIntegration, dicUsers);
                            //    UpdateRecordAction(organizationIntegration);
                            //    var url = ConfigurationManager.AppSettings.Get(Constant.SchedulerJobConstants
                            //        .SchedulerApplicationRoot) + Constant.ApiSyncData.Organization;

                            //    var param = JsonConvert.SerializeObject(organizationIntegration);
                            //    var response = Post(url, param);
                            //    UpdateUaucLog(organizationIntegration.Id, response.IsSuccessStatusCode);
                            //}

                            break;
                    }
                }
                catch (Exception ex)
                {
                    var integrations = lstUaucIntegrations.Where(t => t.RecordType == recordType).ToList();
                    foreach (var integration in integrations)
                    {
                        if (integration.Status == SchedulerStatus.InProgress)
                        {
                            UpdateUaucLog(integration.RecordId, false, ex);
                        }
                    }
                }
            }
        }

        private async Task SyncChecklist(List<SchedulerJob> lstUaucIntegrations, string recordType, Dictionary<Guid, string> dicUsers)
        {
            var checkListSchedulerJobs = lstUaucIntegrations
                .Where(clsj => clsj.RecordType == recordType).ToList();

            var lstChecklistIds = checkListSchedulerJobs.Select(t => t.RecordId).ToList();
            var lstChecklists = unitOfWork.MDCheckListRepository
                .GetQuery(t => lstChecklistIds.Contains(t.Id)).ToList();

            await CancelIntegration(lstChecklists
                .Where(t => !UhseEnterpriseIds.Contains(t.NewMdEnterpriseId)).Select(t => t.Id)
                .ToList());
            lstChecklists = lstChecklists.Where(t => UhseEnterpriseIds.Contains(t.NewMdEnterpriseId))
                .ToList();
            foreach (var checklist in lstChecklists)
            {
                try
                {
                    CheckListIntegrationModel checkListIntegration =
                        Mapper.Map<MDCheckList, CheckListIntegrationModel>(checklist);
                    checkListIntegration.IsActive = checklist.IsActive;

                    if (checklist.ParentId.HasValue)
                    {
                        var checklistNameParent = unitOfWork.MDCheckListRepository
                            .GetQuery(true).FirstOrDefault(a => a.Id == checklist.ParentId);
                        if (checklistNameParent != null)
                        {
                            checkListIntegration.ParentChecklistName = checklistNameParent.Name;
                        }
                    }

                    checkListIntegration.Description = checklist.Description;
                    checkListIntegration.Type = checklist.Type;
                    checkListIntegration.TenantId = UhseEnterprises[checklist.NewMdEnterpriseId];
                    UpdateModel(checkListIntegration, dicUsers);
                    UpdateRecordAction(checkListIntegration);
                    var url = ConfigurationManager.AppSettings.Get(Constant.SchedulerJobConstants
                        .SchedulerApplicationRoot) + Constant.ApiSyncData.UaucCCheckList;

                    var param = JsonConvert.SerializeObject(checkListIntegration);
                    var response = await PostAsync(url, param);
                    UpdateUaucLog(checklist.Id, response.IsSuccessStatusCode);
                }
                catch (Exception ex)
                {
                    UpdateUaucLog(checklist.Id, false, ex);
                }
            }
        }

        private async Task SyncLocation(List<SchedulerJob> lstUaucIntegrations, string recordType, Dictionary<Guid, string> dicUsers)
        {
            var locationSchedulerJobs = lstUaucIntegrations
                .Where(lsj => lsj.RecordType == recordType).Select(c => c.RecordId).ToList();

            var locations =
                unitOfWork.MDLocationRepository.GetQuery()
                    .Where(l => locationSchedulerJobs.Contains(l.Id)).ToList();
            await CancelIntegration(locations.Where(t => !UhseEnterpriseIds.Contains(t.MDEnterpriseId))
                .Select(t => t.Id).ToList());
            locations = locations.Where(t => UhseEnterpriseIds.Contains(t.MDEnterpriseId)).ToList();

            foreach (var location in locations)
            {
                try
                {
                    var locationIntegration =
                        Mapper.Map<MDLocation, LocationIntegrationModel>(location);

                    var locationTypeName = unitOfWork.MDLocationTypeRepository.GetQuery()
                        .Where(lt => lt.Id == location.LocationTypeId && lt.IsActive)
                        .Select(lt => lt.Name).FirstOrDefault();

                    locationIntegration.LocationTypeName = locationTypeName;
                    locationIntegration.TenantId = UhseEnterprises[location.MDEnterpriseId];
                    UpdateModel(locationIntegration, dicUsers);
                    UpdateRecordAction(locationIntegration);
                    var url = ConfigurationManager.AppSettings.Get(Constant.SchedulerJobConstants
                        .SchedulerApplicationRoot) + Constant.ApiSyncData.Location;

                    var param = JsonConvert.SerializeObject(locationIntegration);
                    var response = await PostAsync(url, param);
                    UpdateUaucLog(location.Id, response.IsSuccessStatusCode);
                }
                catch (Exception ex)
                {
                    UpdateUaucLog(location.Id, false, ex);
                }
            }
        }

        public string CheckUserDeleted = @"IF EXISTS
(
    SELECT 1
    FROM dbo.AspNetUsers
    WHERE Id = '{0}'
          AND IsDeleted = 1
)
BEGIN
    UPDATE dbo.AspNetUsers
    SET IsDeleted = 0
    WHERE Id = '{0}';
END;";

        private async Task SyncUaucReport(List<SchedulerJob> lstUaucIntegrations)
        {
            var workflowInstances = unitOfWork.WorkflowInstanceRepository.GetQuery();
            var workflowHistories = unitOfWork.WorkflowHistoryRepository.GetQuery();
            var mdEnterprises = unitOfWork.MDEnterpriseRepository.GetQuery();
            var mdSWACategories = unitOfWork.MDSWACategoryRepository.GetQuery();
            var uaucReportChecklist = unitOfWork.UAUCReportChecklistRepository.GetQuery();
            var uaucReportActivity = unitOfWork.UAUCReportActivityRepository.GetQuery();

            var lstEnterpriseUaucReports =
                lstUaucIntegrations.Where(t =>
                    t.RecordType == Constant.TableName.UAUCReport).ToList();

            var lstEnterpriseUaucReportIds = lstEnterpriseUaucReports.Select(t => t.RecordId).ToList();


            var lstUaucs = await unitOfWork.UAUCReportRepository.GetQuery()
                .Where(t => lstEnterpriseUaucReportIds.Contains(t.Id))
                .ToListAsync();

            await CancelIntegration(lstUaucs.Where(t => !UhseEnterpriseIds.Contains(t.MDEnterpriseId)).Select(t => t.Id)
                .ToList());
            lstUaucs = lstUaucs.Where(t => UhseEnterpriseIds.Contains(t.MDEnterpriseId)).ToList();

            var lstUaucIntegrationModels = lstUaucs.Where(t => lstEnterpriseUaucReportIds.Contains(t.Id))
                .Select(t => Mapper.Map<UAUCReportIntegrationModel>(t)).ToList();

            var enterpriseMappingQuery = from q in lstUaucs
                                         join e in mdEnterprises on q.MDEnterpriseId equals e.Id
                                         join s in mdSWACategories on q.MDSWACategoryId equals s.Id into temp
                                         from s in temp.DefaultIfEmpty()
                                         select new
                                         {
                                             q.Id,
                                             q.MDEnterpriseId,
                                             TenantId = e.UhseTenantId,
                                             InsertedByName = q.InsertedBy?.UserName,
                                             UpdatedByName = q.UpdatedBy?.UserName,
                                             ResumptionAuthorityName = q.ResumptionAuthority?.UserName,
                                             MDSWACategoryName = s != null ? s.Name : string.Empty
                                         };



            var enterpriseMappingList = enterpriseMappingQuery.ToList();



            lstUaucIntegrationModels.ForEach(t =>
            {
                var enterpriseMapping = enterpriseMappingList.FirstOrDefault(m => m.Id == t.Id);
                if (enterpriseMapping != null)
                {
                    t.TenantId = enterpriseMapping.TenantId;

                    t.ChecklistIds = uaucReportChecklist.Where(c => c.UAUCReportId == t.Id).Select(m => m.ChecklistId)
                        .ToList();

                    t.ChecklistNames = unitOfWork.MDCheckListRepository.GetQuery(m => t.ChecklistIds.Contains(m.Id))
                        .Select(m => m.Name).ToList();

                    t.lstCheckList = uaucReportChecklist.Where(c => c.UAUCReportId == t.Id)
                        .Select(m => new UAUCReportCheckListIntegrationModel
                        {
                            CheckListId = m.ChecklistId,
                            Remark = m.Remark
                        }).ToList();

                    t.ActivityIds = uaucReportActivity.Where(a => a.UAUCReportId == t.Id).Select(a => a.ActivityId)
                        .ToList();

                    if (t.ActivityIds != null)
                    {
                        t.lstActivity = unitOfWork.MDActivityRepository.GetQuery()
                            .Where(u => t.ActivityIds.Contains(u.Id))
                            .Select(a => new UAUCReportActivityIntegration
                            {
                                Name = a.Name,
                                Id = a.Id
                            }).ToList();
                    }

                    t.Status = workflowInstances.FirstOrDefault(c => c.RecordId == t.Id) != null
                        ? workflowInstances.FirstOrDefault(c => c.RecordId == t.Id).WorkflowState.DisplayName
                        : Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Draft;

                    t.WorkflowRemark = workflowHistories.Where(c => c.RecordId == t.Id)
                        .OrderByDescending(c => c.InsertedAt).Select(c => c.Remark).FirstOrDefault();

                    t.InsertedByName = enterpriseMapping.InsertedByName;
                    t.UpdatedByName = enterpriseMapping.UpdatedByName;

                    t.ResumptionAuthorityUserName = enterpriseMapping.ResumptionAuthorityName;
                    t.MDSWACategoryName = enterpriseMapping.MDSWACategoryName;
                    if (t.LevelId != null)
                    {
                        t.LevelName = unitOfWork.EnumerationItemRepository.GetQueryById(t.LevelId.Value)
                            .Select(l => l.Name).FirstOrDefault();
                    }

                }
            });

            var lstUserIds = lstUaucIntegrationModels.Where(t => string.IsNullOrEmpty(t.InsertedByName)).Select(t => t.InsertedBy).ToList();
            lstUserIds.AddRange(lstUaucIntegrationModels.Where(t => string.IsNullOrEmpty(t.UpdatedByName)).Select(t => t.UpdatedBy));

            foreach (var userId in lstUserIds)
            {
                var query = string.Format(CheckUserDeleted, userId);
                await unitOfWork.ExecuteSqlCommandAsync(query);
            }

            foreach (var uaucReportIntegration in lstUaucIntegrationModels)
            {
                try
                {
                    if (string.IsNullOrEmpty(uaucReportIntegration.InsertedByName))
                    {
                        uaucReportIntegration.InsertedByName = unitOfWork.UserRepository.GetQueryWithDeleted().Where(u => u.Id == uaucReportIntegration.InsertedBy).Select(u => u.UserName).FirstOrDefault();
                    }
                    if (string.IsNullOrEmpty(uaucReportIntegration.UpdatedByName))
                    {
                        uaucReportIntegration.UpdatedByName = unitOfWork.UserRepository.GetQueryWithDeleted().Where(u => u.Id == uaucReportIntegration.UpdatedBy).Select(u => u.UserName).FirstOrDefault();
                    }
                    var uaucReport = lstUaucs.Where(u => u.Id == uaucReportIntegration.Id).Select(u => new
                    {
                        NumberOfPeopleObserved = u.NumberOfPeopleObserved,
                        ActivityPerformedBy = u.ActivityPerformedBy,
                        CompanyActivityPerformedBy = u.Company,
                        RemarkActivity = u.Remark,
                        ResumptionAuthorityId = u.ResumptionAuthorityId != null ? u.ResumptionAuthorityId : null
                    }).FirstOrDefault();

                    uaucReportIntegration.PeopleObservation = uaucReport.NumberOfPeopleObserved.HasValue
                        ? uaucReport.NumberOfPeopleObserved.Value
                        : 0;
                    uaucReportIntegration.ActivityPerformed = uaucReport.ActivityPerformedBy;
                    uaucReportIntegration.IsEmployeeActivity = uaucReport.ActivityPerformedBy == "Employee" ? true : false;
                    uaucReportIntegration.CompanyActivityPerformedBy = uaucReport.CompanyActivityPerformedBy;
                    uaucReportIntegration.RemarkActivity = uaucReport.RemarkActivity;

                    if (uaucReport.ResumptionAuthorityId.HasValue)
                    {
                        uaucReportIntegration.ResumptionAuthorityUserName = unitOfWork.UserRepository
                            .GetQueryById(uaucReport.ResumptionAuthorityId.Value).Select(t => t.UserName).FirstOrDefault();
                        if (string.IsNullOrEmpty(uaucReportIntegration.ResumptionAuthorityUserName))
                        {
                            var query = string.Format(CheckUserDeleted, uaucReport.ResumptionAuthorityId);
                            await unitOfWork.ExecuteSqlCommandAsync(query);
                            uaucReportIntegration.ResumptionAuthorityUserName = unitOfWork.UserRepository
                            .GetQueryWithDeleted().Where(u => u.Id == uaucReport.ResumptionAuthorityId).Select(t => t.UserName).FirstOrDefault();
                        }
                        uaucReportIntegration.ResumptionAuthorityUserName =
                            UserHelper.UserNameWithoutDomain(uaucReportIntegration.ResumptionAuthorityUserName);
                    }

                    var url = ConfigurationManager.AppSettings.Get(Constant.SchedulerJobConstants
                        .SchedulerApplicationRoot) + Constant.ApiSyncData.UaucReport;

                    var param = JsonConvert.SerializeObject(uaucReportIntegration);
                    var response = await PostAsync(url, param);
                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception($"{param}");
                    }
                    else
                    {
                        UpdateUaucLog(uaucReportIntegration.Id, true);
                    }

                    var listOtherObserver = unitOfWork.UAUCReportOtherObserverRepository
                        .GetQuery()
                        .Where(o => o.UAUCReportId == uaucReportIntegration.Id).AsEnumerable()
                        .Select(t => Mapper.Map<OtherObserverListIntegrationModel>(t))
                        .OrderBy(o => o.InsertedAt)
                        .ToList();


                    foreach (var otherObserver in listOtherObserver)
                    {
                        otherObserver.TenantId = uaucReportIntegration.TenantId;

                        var urlUaucOtherObserver = ConfigurationManager.AppSettings.Get(Constant.SchedulerJobConstants
                            .SchedulerApplicationRoot) + Constant.ApiSyncData.UaucReportOtherObserver;
                        var paramOtherObserver = JsonConvert.SerializeObject(otherObserver);
                        await PostAsync(urlUaucOtherObserver, paramOtherObserver);
                    }

                    var listOtherEndorser = unitOfWork.UAUCReportOtherEndorserRepository
                        .GetQuery()
                        .Where(c => c.UAUCReportId == uaucReportIntegration.Id).AsEnumerable()
                        .Select(t => Mapper.Map<OtherEndorserListIntegrationModel>(t)).ToList();

                    foreach (var otherEndorser in listOtherEndorser)
                    {
                        otherEndorser.TenantId = uaucReportIntegration.TenantId;


                        var urlUaucOtherEndorser = ConfigurationManager.AppSettings.Get(Constant.SchedulerJobConstants
                            .SchedulerApplicationRoot) + Constant.ApiSyncData.UaucReportOtherEndorser;
                        var paramOtherEndorser = JsonConvert.SerializeObject(otherEndorser);
                        await PostAsync(urlUaucOtherEndorser, paramOtherEndorser);
                    }

                    var listOtherResumptionAuthority = unitOfWork.UAUCReportOtherResumptionAuthorityRepository
                        .GetQuery()
                        .Where(r => r.UAUCReportId == uaucReportIntegration.Id).AsEnumerable()
                        .Select(r => Mapper.Map<OtherResumptionAuthorityListIntegrationModel>(r)).ToList();

                    foreach (var otherResumptionAuthority in listOtherResumptionAuthority)
                    {
                        otherResumptionAuthority.TenantId = uaucReportIntegration.TenantId;
                        otherResumptionAuthority.UserName =
                            UserHelper.UserNameWithoutDomain(otherResumptionAuthority.UserName);

                        var urlUaucOtherResumptionAuthority = ConfigurationManager.AppSettings.Get(Constant
                            .SchedulerJobConstants
                            .SchedulerApplicationRoot) + Constant.ApiSyncData.UaucReportOtherResumptionAuthority;
                        var paramOtherResumptionAuthority = JsonConvert.SerializeObject(otherResumptionAuthority);
                        await PostAsync(urlUaucOtherResumptionAuthority, paramOtherResumptionAuthority);
                    }
                }
                catch (Exception ex)
                {
                    UpdateUaucLog(uaucReportIntegration.Id, false, ex);
                }
            }

        }

        private async Task SyncFinding(List<SchedulerJob> lstUaucIntegrations)
        {
            var lstEnterpriseFindings =
                lstUaucIntegrations.Where(t =>
                    t.RecordType == Constant.TableName.Finding).ToList();

            var lstUserIds = lstEnterpriseFindings.Select(t => t.InsertedById).ToList();
            var dicUsers = unitOfWork.UserRepository.GetQuery().Where(t => lstUserIds.Contains(t.Id)).Select(
                t => new
                {
                    t.Id,
                    t.UserName,
                }).AsEnumerable().ToDictionary(t => t.Id, t => t.UserName);

            var lstEnterpriseFindingIds = lstEnterpriseFindings.Select(t => t.RecordId).ToList();

            var lstFinding = await unitOfWork.FindingRepository.GetQuery()
                .Where(t => lstEnterpriseFindingIds.Contains(t.Id))
                .ToListAsync();

            await CancelIntegration(lstFinding.Where(t => !UhseEnterpriseIds.Contains(t.MDEnterpriseId))
                .Select(t => t.Id).ToList());
            lstFinding = lstFinding.Where(t => UhseEnterpriseIds.Contains(t.MDEnterpriseId)).ToList();

            var lstFindingIntegrationModels = lstFinding.Where(t => lstEnterpriseFindingIds.Contains(t.Id))
                .Select(t => Mapper.Map<FindingIntegrationModel>(t)).ToList();

            var mdEnterprises = unitOfWork.MDEnterpriseRepository.GetQuery();

            var enterpriseMappingQuery = from q in lstFinding
                                         join e in mdEnterprises on q.MDEnterpriseId equals e.Id
                                         select new
                                         {
                                             q.Id,
                                             q.MDEnterpriseId,
                                             TenantId = e.UhseTenantId,
                                             InsertedByName = q.InsertedBy.UserName
                                         };

            var enterpriseMappingList = enterpriseMappingQuery.ToList();

            lstFindingIntegrationModels.ForEach(t =>
            {
                var enterpriseMapping = enterpriseMappingList.FirstOrDefault(m => m.Id == t.Id);
                if (enterpriseMapping != null)
                {
                    t.TenantId = enterpriseMapping.TenantId;
                    t.InsertedByName = enterpriseMapping.InsertedByName;
                }
            });
            foreach (var uaucFindingIntegration in lstFindingIntegrationModels)
            {
                var finding = lstFinding.SingleOrDefault(x => x.Id == uaucFindingIntegration.Id);
                var lstFindingCategory = await unitOfWork.MDFindingCategoryRepository.GetQuery(true)
                    .ToDictionaryAsync(x => x.Id, x => x.Name);
                uaucFindingIntegration.FindingDetails = finding.FindingDetails;
                uaucFindingIntegration.FindingCategoryName = lstFindingCategory.ContainsKey(finding.FindingCategoryId)
                    ? lstFindingCategory[finding.FindingCategoryId]
                    : string.Empty;
                UpdateModel(uaucFindingIntegration, dicUsers);
                var url = ConfigurationManager.AppSettings.Get(Constant.SchedulerJobConstants
                    .SchedulerApplicationRoot) + Constant.ApiSyncData.Finding;

                var param = JsonConvert.SerializeObject(uaucFindingIntegration);
                var response = await PostAsync(url, param);
                UpdateUaucLog(uaucFindingIntegration.Id, response.IsSuccessStatusCode);
            }

        }

        private async Task SyncActionItem(List<SchedulerJob> lstUaucIntegrations)
        {
            var mdEnterprises = unitOfWork.MDEnterpriseRepository.GetQuery();
            var workflowHistories = unitOfWork.WorkflowHistoryRepository.GetQuery();
            var lstEnterpriseActionItems =
                lstUaucIntegrations.Where(t =>
                    t.RecordType == Constant.TableName.ActionItem).ToList();

            var lstEnterpriseActionItemIds = lstEnterpriseActionItems.Select(t => t.RecordId).ToList();

            var lstActionItem = await unitOfWork.ActionItemRepository.GetQuery()
                .Where(t => lstEnterpriseActionItemIds.Contains(t.Id))
                .AsNoTracking().ToListAsync();

            await CancelIntegration(lstActionItem.Where(t => !UhseEnterpriseIds.Contains(t.MDEnterpriseId))
                .Select(t => t.Id).ToList());
            lstActionItem = lstActionItem.Where(t => UhseEnterpriseIds.Contains(t.MDEnterpriseId)).ToList();

            var lstActionItemIntegrationModels = lstActionItem.Where(t => lstEnterpriseActionItemIds.Contains(t.Id))
                .Select(t => Mapper.Map<ActionItemIntegrationModel>(t)).ToList();

            if (lstActionItemIntegrationModels.Count > 0)
            {
                var listId = new
                {
                    ListEnumerationItemId =
                        lstActionItem.Select(x => new List<Guid> { x.ActionTypeId, x.CompletionStatusId }),
                    ListUserSubmitId = lstActionItem.Select(x => x.SubmittedBy),
                    ListPriorityId = lstActionItem.Select(x => x.PriorityId)
                };

                var lstEnumerationItem = unitOfWork.EnumerationItemRepository.GetQuery(x =>
                        x.Enumeration.Name.Contains(Constant.Enumeration.ActionType) ||
                        x.Enumeration.Name.Contains(Constant.Enumeration.UAUCActionCompletionStatus))
                    .Where(x => listId.ListEnumerationItemId.Any(y => y.Contains(x.Id))).Select(x =>
                        new
                        {
                            x.Id,
                            x.Name
                        }).ToDictionary(x => x.Id, x => x.Name);

                var lstUser = unitOfWork.UserRepository.GetQuery(x => listId.ListUserSubmitId.Contains(x.Id)).Select(
                    x => new
                    {
                        x.Id,
                        x.UserName
                    }).ToList().ToDictionary(x => x.Id, x => x.UserName);

                var lstPriority = unitOfWork.PriorityRepository.GetQuery(x => listId.ListPriorityId.Contains(x.Id))
                    .Select(x => new
                    {
                        x.Id,
                        x.Name
                    }).ToList().ToDictionary(x => x.Id, x => x.Name);

                var enterpriseMappingQuery = from q in lstActionItem
                                             join e in mdEnterprises on q.MDEnterpriseId equals e.Id
                                             select new
                                             {
                                                 q.Id,
                                                 q.MDEnterpriseId,
                                                 TenantId = e.UhseTenantId,
                                                 InsertedByName = q.InsertedBy.UserName,
                                                 UpdatedByName = q.UpdatedBy.UserName,
                                                 q.ActionTypeId,
                                                 q.PriorityId,
                                                 q.SubmittedBy,
                                                 q.CompletionStatusId,
                                                 q.ReassignmentApproverId,
                                                 q.ReassignedActionPartyId
                                             };

                var enterpriseMappingList = enterpriseMappingQuery.ToList();

                var lstRecommendedLocation = unitOfWork.ActionItemRecommendedLocationRepository
                    .GetQuery().Select(x => new
                    {
                        x.ActionItemId,
                        x.LocationId
                    });

                var lstLocation = unitOfWork.MDLocationRepository.GetQuery().Select(x => new
                {
                    x.Id,
                    x.LocationParentId
                });

                var lstActionItemRecommendedLocation =
                    (from act in lstActionItem
                     join re in lstRecommendedLocation on act.Id equals re.ActionItemId
                     join lo in lstLocation on re.LocationId equals lo.Id
                     select new { ActionItemId = act.Id, LocationId = lo.Id, lo.LocationParentId }).ToList();

                lstActionItemIntegrationModels.ForEach(t =>
                {
                    var enterpriseMapping = enterpriseMappingList.FirstOrDefault(m => m.Id == t.Id);
                    if (enterpriseMapping != null)
                    {
                        t.TenantId = enterpriseMapping.TenantId;
                        t.InsertedByName = enterpriseMapping.InsertedByName;
                        t.UpdatedByName = enterpriseMapping.UpdatedByName;
                        t.PriorityName = lstPriority.ContainsKey(enterpriseMapping.PriorityId)
                            ? lstPriority[enterpriseMapping.PriorityId]
                            : string.Empty;
                        t.ActionTypeName = lstEnumerationItem.ContainsKey(enterpriseMapping.ActionTypeId)
                            ? lstEnumerationItem[enterpriseMapping.ActionTypeId]
                            : string.Empty;
                        t.CompletionStatus = lstEnumerationItem.ContainsKey(enterpriseMapping.CompletionStatusId)
                            ? lstEnumerationItem[enterpriseMapping.CompletionStatusId]
                            : string.Empty;
                        t.SelectedORCFIds = lstActionItemRecommendedLocation
                            .Where(x => !x.LocationParentId.HasValue && x.ActionItemId == enterpriseMapping.Id)
                            .Select(x => x.LocationId).ToList();
                        t.SelectedLocationIds = lstActionItemRecommendedLocation
                            .Where(x => x.LocationParentId.HasValue && x.ActionItemId == enterpriseMapping.Id)
                            .Select(x => x.LocationId).ToList();
                        t.SubmittedBy = enterpriseMapping.SubmittedBy.HasValue
                            ? lstUser.ContainsKey(enterpriseMapping.SubmittedBy.Value)
                                ? lstUser[enterpriseMapping.SubmittedBy.Value]
                                : string.Empty
                            : string.Empty;
                        t.ReassignmentApprover = enterpriseMapping.ReassignmentApproverId.HasValue
                            ? lstUser.ContainsKey(enterpriseMapping.ReassignmentApproverId.Value)
                                ? lstUser[enterpriseMapping.ReassignmentApproverId.Value]
                                : string.Empty
                            : string.Empty;
                        t.ReassignedActionParty = enterpriseMapping.ReassignedActionPartyId.HasValue
                            ? lstUser.ContainsKey(enterpriseMapping.ReassignedActionPartyId.Value)
                                ? lstUser[enterpriseMapping.ReassignedActionPartyId.Value]
                                : string.Empty
                            : string.Empty;

                        t.WorkflowRemark = workflowHistories.Where(c => c.RecordId == t.Id)
                            .OrderByDescending(c => c.InsertedAt).Select(c => c.Remark).FirstOrDefault();
                    }
                });
            }

            foreach (var uaucActionItemIntegration in lstActionItemIntegrationModels)
            {
                var url = ConfigurationManager.AppSettings.Get(Constant.SchedulerJobConstants
                    .SchedulerApplicationRoot) + Constant.ApiSyncData.ActionItem;

                var param = JsonConvert.SerializeObject(uaucActionItemIntegration);
                var response = await PostAsync(url, param);
                UpdateUaucLog(uaucActionItemIntegration.Id, response.IsSuccessStatusCode);

                var listOtherActionParty = unitOfWork.ActionItemOtherActionPartyRepository
                    .GetQuery()
                    .Where(a => a.ActionItemId == uaucActionItemIntegration.Id).AsEnumerable()
                    .Select(t => Mapper.Map<ActionItemOtherActionPartyIntegrationModel>(t)).ToList();

                foreach (var otherActionParty in listOtherActionParty)
                {
                    otherActionParty.TenantId = uaucActionItemIntegration.TenantId;


                    var urlOtherActionParty = ConfigurationManager.AppSettings.Get(Constant.SchedulerJobConstants
                        .SchedulerApplicationRoot) + Constant.ApiSyncData.ActionItemOtherActionParty;
                    var paramOtherActionParty = JsonConvert.SerializeObject(otherActionParty);
                    await PostAsync(urlOtherActionParty, paramOtherActionParty);
                }

                var listActionVerifier = unitOfWork.ActionVerifierRepository
                    .GetQuery()
                    .Where(av => av.ActionItemId == uaucActionItemIntegration.Id).AsEnumerable()
                    .Select(r => Mapper.Map<ActionVerifiersIntegrationModel>(r)).ToList();

                foreach (var actionVerifier in listActionVerifier)
                {
                    actionVerifier.TenantId = uaucActionItemIntegration.TenantId;

                    var urlActionVerifier = ConfigurationManager.AppSettings.Get(Constant.SchedulerJobConstants
                        .SchedulerApplicationRoot) + Constant.ApiSyncData.ActionVerifier;
                    var paramActionVerifier = JsonConvert.SerializeObject(actionVerifier);
                    await PostAsync(urlActionVerifier, paramActionVerifier);
                }
            }
        }

        public void UpdateModel<T>(T model, Dictionary<Guid, string> userItems) where T : UaucIntegrationModelBase
        {
            model.InsertedByName = userItems.ContainsKey(model.InsertedBy) ? userItems[model.InsertedBy] : string.Empty;
            model.UpdatedByName = userItems.ContainsKey(model.UpdatedBy) ? userItems[model.UpdatedBy] : string.Empty;
        }

        public void UpdateModelForUaucReport<T>(T model, Dictionary<Guid, string> userItems)
            where T : UaucIntegrationModelBase
        {
            model.InsertedByName = !string.IsNullOrEmpty(model.InsertedByName)
                ? model.InsertedByName
                : (userItems.ContainsKey(model.InsertedBy) ? userItems[model.InsertedBy] : "SystemAdmin");
            model.UpdatedByName = !string.IsNullOrEmpty(model.UpdatedByName)
                ? model.UpdatedByName
                : (userItems.ContainsKey(model.UpdatedBy) ? userItems[model.UpdatedBy] : "SystemAdmin");
        }

        public void UpdateRecordAction<T>(T model) where T : UaucIntegrationModelBase
        {
            model.RecordAction = ListUaucSchedulerJobs.Any(t => t.RecordId == model.Id && t.RecordAction == "Create")
                ? "Create"
                : "Update";
        }

        public void UpdateUaucLog(Guid recordId, bool isSuccess, Exception exception = null)
        {
            var msg = exception != null
                ? $"{StringFormatHelper.GetErrorMessage(exception)} - {exception.StackTrace}"
                : null;
            if (DicIntegrationIds != null && DicIntegrationIds.ContainsKey(recordId))
            {
                foreach (var integrationId in DicIntegrationIds[recordId])
                {
                    ScheduleHelper.ChangeStatus(unitOfWork, integrationId, isSuccess, msg);
                }
            }
        }

        public async Task CancelIntegration(List<Guid> recordIds)
        {
            var lstSchedulers = await unitOfWork.SchedulerJobRepository.GetQuery(t => recordIds.Contains(t.RecordId))
                .ToListAsync();
            foreach (var scheduler in lstSchedulers)
            {
                scheduler.Status = SchedulerStatus.Canceled;
                scheduler.Log = "Cancel due to non UHSE tenant/feature";
                unitOfWork.SchedulerJobRepository.Update(scheduler);
            }

            await unitOfWork.SaveChangesAsync();
        }

        public async Task<HttpResponseMessage> PostAsync(string url, string parameters)
        {
            return await ApiHelper.PostAsync(url, parameters);
        }
    }

}
