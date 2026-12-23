using IP.Products.Model.UAUCIntegration;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Domain.Helpers;
using Petronas.Model.Entities;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUCIntegration
{
    public partial class SyncDataFromHseHandler : BaseHandler, ICommandHandler<UAUCIntegrationModel, List<IntegrationResponseModel>>
    {
        #region OtherObserver

        private async Task<bool> CreateUaucReportOtherObserver(OtherObserverListIntegrationModel request)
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

                if (inserter == null)
                {
                    try
                    {
                        var userInformationRequest = ApiHelper.Get(HseApiUrl + "GetUserInformation" + "?userName=" +
                                                                   request.InsertedByName + "&tenantId=" +
                                                                   request.TenantId);

                        if (userInformationRequest.IsSuccessStatusCode)
                        {
                            var userData = userInformationRequest.Content.ReadAsAsync<UAUCIntegrationModel>().Result;

                            foreach (var userItem in userData.ListUserProfileIntegration)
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

                                    if (!existUser)
                                    {
                                        var result = await CreateUserIntegrationProfile(userItem);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    // ignored
                                }
                            }

                        }
                    }
                    catch
                    {
                        // ignored
                    }
                }
            }

            var updaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
            var updater = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == updaterUserName).FirstOrDefaultAsync();
            if (updater == null)
            {
                updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
            }

            if (request.IsRegisterUser)
            {
                var user = await unitOfWork.UserRepository.GetQuery()
                          .Where(a => a.UserName == request.UserName)
                          .Select(b => new
                          {
                              id = b.Id,
                              displayName = b.DisplayName,
                          })
                          .FirstOrDefaultAsync();

                var entity = new Model.Entities.UAUC.UAUCReportOtherObserver
                {
                    Id = request.Id,
                    UserName = request.UserName,
                    DisplayName = user.displayName != null ? user.displayName : null,
                    UAUCReportId = request.UAUCReportId,
                    UserId = user.id != Guid.Empty ? user.id : Guid.Empty,
                    IsRegisterUser = request.IsRegisterUser,
                    IsDeleted = request.IsDeleted,
                    InsertedAt = request.InsertedAt,
                    InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty,
                    UpdatedAt = request.UpdatedAt,
                    UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty,
                };
                unitOfWork.UAUCReportOtherObserverRepository.Add(entity);
                var mdEnterpriseId = enterpriseId;
                var uaucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.UAUCReportId);
                if (uaucReport != null)
                {
                    mdEnterpriseId = uaucReport.MDEnterpriseId;
                }
                //Add role user Other Observer
                if (entity.UserId != Guid.Empty)
                {
                    var isInRoleActionParty = await _userManager.IsInRoleAsync(entity.UserId.Value, Constant.UserRole.UAUCReporter);
                    if (!isInRoleActionParty)
                    {
                        await UserHelper.AddUserRole(unitOfWork, entity.UserId.Value, Constant.UserRole.UAUCReporter);
                    }
                    await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCReporter, entity.UserId.Value, enterpriseId, true);
                }
                await UserHelper.AddEnterpriseUserMapping(unitOfWork, user.id, mdEnterpriseId);

            }
            else
            {
                var entity = new Model.Entities.UAUC.UAUCReportOtherObserver
                {
                    Id = request.Id,
                    UserName = request.UserName,
                    DisplayName = request.DisplayName,
                    UAUCReportId = request.UAUCReportId,
                    UserId = null,
                    IsRegisterUser = request.IsRegisterUser,
                    IsDeleted = request.IsDeleted,
                    InsertedAt = request.InsertedAt,
                    InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty,
                    UpdatedAt = request.UpdatedAt,
                    UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty,
                };
                unitOfWork.UAUCReportOtherObserverRepository.Add(entity);
            }

            await unitOfWork.SaveChangesAsync();

            return true;

        }

        private async Task<bool> UpdateUaucReportOtherObserver(OtherObserverListIntegrationModel request)
        {
            var entity = await unitOfWork.UAUCReportOtherObserverRepository.GetQuery()
                .Where(a => a.Id == request.Id).FirstOrDefaultAsync();

            if (entity == null)
                return false;

            var inserterUserName = StringFormatHelper.AddCredentialSource(request.InsertedByName);

            var inserter = await unitOfWork.UserRepository.GetQuery()
               .Where(a => a.UserName == inserterUserName).FirstOrDefaultAsync();

            if (inserter == null)
            {
                inserter = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.InsertedByName).FirstOrDefaultAsync();

                if (inserter == null)
                {
                    try
                    {
                        var userInformationRequest = ApiHelper.Get(HseApiUrl + "GetUserInformation" + "?userName=" +
                                                                   request.InsertedByName + "&tenantId=" +
                                                                   request.TenantId);

                        if (userInformationRequest.IsSuccessStatusCode)
                        {
                            var userData = userInformationRequest.Content.ReadAsAsync<UAUCIntegrationModel>().Result;

                            foreach (var userItem in userData.ListUserProfileIntegration)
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

                                    if (!existUser)
                                    {
                                        var result = await CreateUserIntegrationProfile(userItem);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    // ignored
                                }
                            }

                        }
                    }
                    catch
                    {
                        // ignored
                    }
                }
            }

            var updaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
            var updater = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == updaterUserName).FirstOrDefaultAsync();
            if (updater == null)
            {
                updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
            }

            if (request.IsRegisterUser)
            {
                var user = await unitOfWork.UserRepository.GetQuery()
                         .Where(a => a.UserName == request.UserName)
                         .Select(b => new
                         {
                             id = b.Id,
                             displayName = b.DisplayName,
                         })
                         .FirstOrDefaultAsync();

                entity.UAUCReportId = request.UAUCReportId;
                entity.UserName = request.UserName;
                entity.DisplayName = user.displayName != null ? user.displayName : null;
                entity.UserId = user.id != Guid.Empty ? user.id : Guid.Empty;
                entity.IsRegisterUser = request.IsRegisterUser;
                entity.InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty;
                entity.UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty;

                unitOfWork.UAUCReportOtherObserverRepository.Update(entity);
            }
            else
            {
                entity.UAUCReportId = request.UAUCReportId;
                entity.UserName = request.UserName;
                entity.DisplayName = request.DisplayName;
                entity.UserId = null;
                entity.IsRegisterUser = request.IsRegisterUser;
                entity.InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty;
                entity.UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty;

                unitOfWork.UAUCReportOtherObserverRepository.Update(entity);
            }

            await unitOfWork.SaveChangesAsync();

            return true;
        }

        #endregion

        #region OtherEndorser

        private async Task<bool> CreateUaucReportOtherEndorser(OtherEndorserListIntegrationModel request)
        {
            var enterpriseId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Where(c => c.UhseTenantId == request.TenantId)
                .Select(d => d.Id).FirstOrDefaultAsync();


            var userId = await unitOfWork.UserRepository.GetQuery()
                     .Where(a => a.UserName == request.UserName)
                     .Select(b => b.Id).FirstOrDefaultAsync();

            var inserterUserName = StringFormatHelper.AddCredentialSource(request.InsertedByName);
            var inserter = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == inserterUserName).FirstOrDefaultAsync();
            if (inserter == null)
            {
                inserter = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.InsertedByName).FirstOrDefaultAsync();

                if (inserter == null)
                {
                    try
                    {
                        var userInformationRequest = ApiHelper.Get(HseApiUrl + "GetUserInformation" + "?userName=" +
                                                                   request.InsertedByName + "&tenantId=" +
                                                                   request.TenantId);

                        if (userInformationRequest.IsSuccessStatusCode)
                        {
                            var userData = userInformationRequest.Content.ReadAsAsync<UAUCIntegrationModel>().Result;

                            foreach (var userItem in userData.ListUserProfileIntegration)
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

                                    if (!existUser)
                                    {
                                        var result = await CreateUserIntegrationProfile(userItem);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    // ignored
                                }
                            }

                        }
                    }
                    catch
                    {
                        // ignored
                    }
                }
            }

            var updaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
            var updater = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == updaterUserName).FirstOrDefaultAsync();
            if (updater == null)
            {
                updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
            }

            var entity = new Model.Entities.UAUCReportOtherEndorser
            {
                Id = request.Id,
                UserName = request.UserName,
                UAUCReportId = request.UAUCReportId,
                UserId = userId != Guid.Empty ? userId : Guid.Empty,
                IsDeleted = request.IsDeleted,
                InsertedAt = request.InsertedAt,
                InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty,
                UpdatedAt = request.UpdatedAt,
                UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty,
            };
            unitOfWork.UAUCReportOtherEndorserRepository.Add(entity);
            var mdEnterpriseId = enterpriseId;
            var uaucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.UAUCReportId);
            if (uaucReport != null)
            {
                mdEnterpriseId = uaucReport.MDEnterpriseId;
            }
            await UserHelper.AddEnterpriseUserMapping(unitOfWork, userId, mdEnterpriseId);

            await unitOfWork.SaveChangesAsync();

            return true;

        }

        private async Task<bool> UpdateUaucReportOtherEndorser(OtherEndorserListIntegrationModel request)
        {
            var entity = await unitOfWork.UAUCReportOtherEndorserRepository.GetQuery()
                .Where(a => a.Id == request.Id).FirstOrDefaultAsync();

            if (entity == null)
                return false;

            var userId = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == request.UserName)
                .Select(b => b.Id).FirstOrDefaultAsync();

            var inserterUserName = StringFormatHelper.AddCredentialSource(request.InsertedByName);

            var inserter = await unitOfWork.UserRepository.GetQuery()
               .Where(a => a.UserName == inserterUserName).FirstOrDefaultAsync();

            if (inserter == null)
            {
                inserter = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.InsertedByName).FirstOrDefaultAsync();

                if (inserter == null)
                {
                    try
                    {
                        var userInformationRequest = ApiHelper.Get(HseApiUrl + "GetUserInformation" + "?userName=" +
                                                                   request.InsertedByName + "&tenantId=" +
                                                                   request.TenantId);

                        if (userInformationRequest.IsSuccessStatusCode)
                        {
                            var userData = userInformationRequest.Content.ReadAsAsync<UAUCIntegrationModel>().Result;

                            foreach (var userItem in userData.ListUserProfileIntegration)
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

                                    if (!existUser)
                                    {
                                        var result = await CreateUserIntegrationProfile(userItem);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    // ignored
                                }
                            }

                        }
                    }
                    catch
                    {
                        // ignored
                    }
                }
            }

            var updaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
            var updater = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == updaterUserName).FirstOrDefaultAsync();
            if (updater == null)
            {
                updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
            }

            entity.UAUCReportId = request.UAUCReportId;
            entity.UserName = request.UserName;
            entity.UserId = userId != Guid.Empty ? userId : Guid.Empty;
            entity.InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty;
            entity.UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty;

            unitOfWork.UAUCReportOtherEndorserRepository.Update(entity);

            await unitOfWork.SaveChangesAsync();

            return true;
        }

        #endregion

        #region OtherResumptionAuthority
        private async Task<bool> CreateUaucReportOtherResumptionAuthority(OtherResumptionAuthorityListIntegrationModel request)
        {
            var enterpriseId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Where(c => c.UhseTenantId == request.TenantId)
                .Select(d => d.Id).FirstOrDefaultAsync();


            var userId = await unitOfWork.UserRepository.GetQuery()
                     .Where(a => a.UserName == request.UserName)
                     .Select(b => b.Id).FirstOrDefaultAsync();

            var inserterUserName = StringFormatHelper.AddCredentialSource(request.InsertedByName);
            var inserter = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == inserterUserName).FirstOrDefaultAsync();
            if (inserter == null)
            {
                inserter = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.InsertedByName).FirstOrDefaultAsync();

                if (inserter == null)
                {
                    try
                    {
                        var userInformationRequest = ApiHelper.Get(HseApiUrl + "GetUserInformation" + "?userName=" +
                                                                   request.InsertedByName + "&tenantId=" +
                                                                   request.TenantId);

                        if (userInformationRequest.IsSuccessStatusCode)
                        {
                            var userData = userInformationRequest.Content.ReadAsAsync<UAUCIntegrationModel>().Result;

                            foreach (var userItem in userData.ListUserProfileIntegration)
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

                                    if (!existUser)
                                    {
                                        var result = await CreateUserIntegrationProfile(userItem);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    // ignored
                                }
                            }

                        }
                    }
                    catch
                    {
                        // ignored
                    }
                }
            }

            var updaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
            var updater = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == updaterUserName).FirstOrDefaultAsync();
            if (updater == null)
            {
                updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
            }

            var entity = new Model.Entities.UAUCReportOtherResumptionAuthority
            {
                Id = request.Id,
                UserName = request.UserName,
                UAUCReportId = request.UAUCReportId,
                UserId = userId != Guid.Empty ? userId : Guid.Empty,
                IsDeleted = request.IsDeleted,
                InsertedAt = request.InsertedAt,
                InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty,
                UpdatedAt = request.UpdatedAt,
                UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty,
            };
            unitOfWork.UAUCReportOtherResumptionAuthorityRepository.Add(entity);
            var mdEnterpriseId = enterpriseId;
            var uaucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.UAUCReportId);
            if (uaucReport != null)
            {
                mdEnterpriseId = uaucReport.MDEnterpriseId;
            }
            await UserHelper.AddEnterpriseUserMapping(unitOfWork, userId, mdEnterpriseId);

            await unitOfWork.SaveChangesAsync();

            return true;

        }


        private async Task<bool> UpdateUaucReportOtherResumptionAuthority(OtherResumptionAuthorityListIntegrationModel request)
        {
            var entity = await unitOfWork.UAUCReportOtherResumptionAuthorityRepository.GetQuery()
                .Where(a => a.Id == request.Id).FirstOrDefaultAsync();

            if (entity == null)
                return false;

            var userId = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == request.UserName)
                .Select(b => b.Id).FirstOrDefaultAsync();

            var inserterUserName = StringFormatHelper.AddCredentialSource(request.InsertedByName);

            var inserter = await unitOfWork.UserRepository.GetQuery()
               .Where(a => a.UserName == inserterUserName).FirstOrDefaultAsync();

            if (inserter == null)
            {
                inserter = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.InsertedByName).FirstOrDefaultAsync();

                if (inserter == null)
                {
                    try
                    {
                        var userInformationRequest = ApiHelper.Get(HseApiUrl + "GetUserInformation" + "?userName=" +
                                                                   request.InsertedByName + "&tenantId=" +
                                                                   request.TenantId);

                        if (userInformationRequest.IsSuccessStatusCode)
                        {
                            var userData = userInformationRequest.Content.ReadAsAsync<UAUCIntegrationModel>().Result;

                            foreach (var userItem in userData.ListUserProfileIntegration)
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

                                    if (!existUser)
                                    {
                                        var result = await CreateUserIntegrationProfile(userItem);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    // ignored
                                }
                            }

                        }
                    }
                    catch
                    {
                        // ignored
                    }
                }
            }

            var updaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
            var updater = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == updaterUserName).FirstOrDefaultAsync();
            if (updater == null)
            {
                updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
            }

            entity.UAUCReportId = request.UAUCReportId;
            entity.UserName = request.UserName;
            entity.UserId = userId != Guid.Empty ? userId : Guid.Empty;
            entity.InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty;
            entity.UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty;

            unitOfWork.UAUCReportOtherResumptionAuthorityRepository.Update(entity);

            await unitOfWork.SaveChangesAsync();

            return true;
        }


        #endregion

        #region UAUCReport

        private async Task<UAUCReport> CreateUaucReport(UAUCReportIntegrationModel request, bool isUpdateRunningNumber)
        {
            var queryChecklist = unitOfWork.MDCheckListRepository.GetQuery();

            var workflowState = string.Empty;
            var isExist = await unitOfWork.UAUCReportRepository.GetQuery().AnyAsync(c => c.Id == request.Id);

            var endorserUserName = StringFormatHelper.AddCredentialSource(request.EndorserUserName);

            var endorser = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == endorserUserName).FirstOrDefaultAsync();

            if (request.EndorserUserName != null)
            {
                if (endorser == null)
                {
                    endorser = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == request.EndorserUserName).FirstOrDefaultAsync();
                }
            }
            else
            {
                endorser = null;
            }


            var resumptionAuthorityUserName = StringFormatHelper.AddCredentialSource(request.ResumptionAuthorityUserName);
            var resumptionAuthority = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == resumptionAuthorityUserName).FirstOrDefaultAsync();

            if (request.ResumptionAuthorityUserName != null)
            {
                if (resumptionAuthority == null)
                {
                    resumptionAuthority = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == request.ResumptionAuthorityUserName).FirstOrDefaultAsync();
                }
            }
            else
            {
                resumptionAuthority = null;
            }

            var inserterUserName = StringFormatHelper.AddCredentialSource(request.InsertedByName);
            var inserter = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == inserterUserName).FirstOrDefaultAsync();
            if (inserter == null)
            {
                inserter = await unitOfWork.UserRepository.GetQuery(true)
                    .Where(a => a.UserName == request.InsertedByName).FirstOrDefaultAsync();

                if (inserter == null)
                {
                    try
                    {
                        var userInformationRequest = ApiHelper.Get(HseApiUrl + "GetUserInformation" + "?userName=" +
                                                                   request.InsertedByName + "&tenantId=" +
                                                                   request.TenantId);

                        if (userInformationRequest.IsSuccessStatusCode)
                        {
                            var userData = userInformationRequest.Content.ReadAsAsync<UAUCIntegrationModel>().Result;

                            foreach (var userItem in userData.ListUserProfileIntegration)
                            {
                                try
                                {
                                    var userCheckName = userItem.UserName;
                                    if (!userItem.IsNonAdUser)
                                    {
                                        userCheckName = StringFormatHelper.AddCredentialSource(userItem.UserName);
                                    }

                                    var user = await unitOfWork.UserRepository.GetQuery(true)
                                        .FirstOrDefaultAsync(x => x.UserName == userCheckName || x.Id == userItem.Id);

                                    if (user == null)
                                    {
                                        var result = await CreateUserIntegrationProfile(userItem);
                                        inserter = await unitOfWork.UserRepository.GetQuery(true)
                                        .FirstOrDefaultAsync(x => x.UserName == userCheckName || x.Id == userItem.Id);
                                    }
                                    else
                                    {
                                        inserter = user;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    // ignored
                                }
                            }

                        }
                    }
                    catch
                    {
                        // ignored
                    }
                }
            }

            var updaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
            var updater = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == updaterUserName).FirstOrDefaultAsync();
            if (updater == null)
            {
                updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
            }

            var enterpriseId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Where(c => c.UhseTenantId == request.TenantId)
                .Select(d => d.Id).FirstOrDefaultAsync();

            var levelId = await unitOfWork.EnumerationRepository.GetQuery()
                .Where(e => e.Name.Equals("Level"))
                .Select(d => d.Id).FirstOrDefaultAsync();

            var levelEnumId = await unitOfWork.EnumerationItemRepository.GetQuery()
                .Where(e => e.Name == request.LevelName && e.EnumerationId == levelId).Select(x => x.Id)
                .FirstOrDefaultAsync();

            if (enterpriseId == null)
                throw new ArgumentException(Constant.ErrorFromServer + "Can not detect enterprise. Please try again!");

            if (!isExist)
            {
                var entity = new UAUCReport
                {
                    Id = request.Id,
                    IsSubmitOwnReport = request.IsSubmitOwnReport,
                    TypeOfSubmission = request.IsSubmitOwnReport
                          ? Constant.UAUC.SubmitReportType.SubmitOwnReport
                          : Constant.UAUC.SubmitReportType.SubmitOnBehalf,
                    IsRegisteredUser = request.IsRegisteredUser,
                    Department = request.Department,
                    ObservationDateTime = request.ObservationDateTime.Value,
                    ExactLocation = request.ExactLocation,
                    Observation = request.Observation,
                    HazardDescription = request.HazardDescription,
                    IsNearMiss = request.IsNearMiss,
                    CorrectionImmediateAction = request.CorrectionImmediateAction,
                    CorrectionImmediateActionStatusId = Guid.Empty,
                    EndorserUserName = request.EndorserUserName,
                    EndorserUserId = endorser != null ? (Guid?)endorser.Id : null,
                    ResumptionAuthorityId = resumptionAuthority != null ? (Guid?)resumptionAuthority.Id : null,
                    WorkflowInstanceId = Guid.Empty,
                    HasSubmittedAllFindings = request.HasSubmittedAllFindings,
                    IsProcessSafety = request.IsProcessSafety,
                    StopWork = request.StopWork,
                    ActionTaken = request.ActionTaken,
                    //CompanyId = !string.IsNullOrEmpty(request.Company) ? Guid.Parse(request.Company) : (Guid?)null,
                    CompanyId = request.CompanyId,
                    SponsoringDepartmentId = request.SponsoringDepartmentId,
                    IsExternalReporter = request.IsExternalReporter,
                    MDEnterpriseId = enterpriseId,
                    IsDeleted = request.IsDeleted,
                    InsertedAt = request.InsertedAt,
                    InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty,
                    UpdatedAt = request.UpdatedAt,
                    UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty,
                    IsSyncFromUhse = true,
                    SubmittedDate = request.SubmittedDate,
                    ActivityPerformedBy = request.ActivityPerformed,
                    NumberOfPeopleObserved = request.PeopleObservation,
                    Remark = request.RemarkActivity,
                    Company = request.CompanyActivityPerformedBy,
                    PtwNumber = request.PtwNumber,
                    PtwRelated = request.PtwRelated,
                    IsProcessArea = request.IsProcessArea
                };

                if (levelEnumId != Guid.Empty)
                {
                    entity.LevelId = levelEnumId;
                }

                var opuId = enterpriseId;
                if (opuId != Guid.Empty)
                {
                    entity.BuId = EnterpriseLocationHelper.GetHigherIdByLowerLevelId(unitOfWork, opuId, Constant.EnterpriseType.BusinessUnit);
                }

                if (!string.IsNullOrEmpty(request.MDSWACategoryName))
                {
                    var mdSwaCategory = unitOfWork.MDSWACategoryRepository.GetQuery().FirstOrDefault(c => c.Name.Equals(request.MDSWACategoryName));
                    if (mdSwaCategory != null)
                    {
                        entity.MDSWACategoryId = mdSwaCategory.Id;
                    }
                }

                if (request.IsSubmitOwnReport)
                {
                    entity.Reporter = request.Reporter;
                    entity.ReporterId = entity.InsertedById;
                    entity.Department = string.Empty;
                }

                if (!request.IsSubmitOwnReport && request.IsRegisteredUser)
                {
                    var reporterUserName = StringFormatHelper.AddCredentialSource(request.Reporter);
                    var reporterUser = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == reporterUserName).FirstOrDefaultAsync();

                    if (reporterUser == null)
                    {
                        reporterUser = await unitOfWork.UserRepository.GetQuery()
                            .Where(a => a.UserName == request.Reporter).FirstOrDefaultAsync();
                    }
                    if (reporterUser != null)
                    {
                        entity.ReporterId = reporterUser.Id;
                        entity.Reporter = reporterUser.DisplayName;
                    }
                }

                if (!request.IsSubmitOwnReport && !request.IsRegisteredUser)
                {
                    entity.Reporter = request.Reporter;
                    entity.ReporterId = null;
                }

                if (request.LocationId != null)
                {
                    entity.LocationId = request.LocationId;

                    var mdEnterprisePdtId = unitOfWork.MDLocationRepository.GetQuery()
                                        .Where(l => l.Id == request.LocationId)
                                        .Select(l => l.MDEnterprisePdtId).FirstOrDefault();

                    entity.MDEnterprisePdtId = mdEnterprisePdtId;
                }

                entity.IsUnsafeAct = request.IsUnsafeAct;
                entity.IsUnsafeCondition = request.IsUnsafeCondition;
                entity.IsSafeAct = request.IsSafeAct;

                var opu = await unitOfWork.MDEnterpriseRepository.GetQuery().Where(t => t.Id == enterpriseId).FirstOrDefaultAsync();

                // Update Hazard Classification

                entity.HazardClassification = string.Join("; ", request.HazardClassification);

                if (entity.ReporterId != null)
                {
                    var reporterInfor = await unitOfWork.UserRepository.GetQueryWithInactive(d => d.Id == entity.ReporterId).Select(t => new { t.CredentialSourceId, t.CompanyOid, t.OracleCompanyName }).FirstOrDefaultAsync();
                    entity.IsStaff = reporterInfor.CredentialSourceId.HasValue;
                    entity.CompanyOid = reporterInfor.CompanyOid;
                    entity.OracleCompanyName = reporterInfor.OracleCompanyName;
                }

                entity.RunningNumber = request.RunningNumber;
                entity.ReportNo = string.Format(Constant.UAUC.ReferenceNoFormat.UAUCReportNo, opu.AcronymName,
                    entity.ObservationDateTime.Value.Year, entity.RunningNumber);

                if (request.lstCheckList != null)
                {
                    var lstChecklistIds = request.lstCheckList.Select(t => t.CheckListId).ToList();
                    var lstChecklistObjs = unitOfWork.MDCheckListRepository.GetQuery(t => lstChecklistIds.Contains(t.Id))
                        .Select(t => new
                        {
                            Name = t.Name,
                            ParentName = t.Parent.Name
                        })
                        .OrderBy(t => t.Name)
                        .ToList();

                    entity.Checklist = string.Join(";", lstChecklistObjs.Select(d => d.Name));
                    var listParentChecklist = lstChecklistObjs.Where(d => !string.IsNullOrEmpty(d.ParentName)).Select(d => d.ParentName).Distinct().ToList();
                    if (listParentChecklist.Any())
                        entity.ParentChecklistNames = $";{string.Join("; ", listParentChecklist)};";
                    else
                        entity.ParentChecklistNames = null;
                }

                unitOfWork.UAUCReportRepository.AddWithoutLog(entity);

                await unitOfWork.SaveChangesAsync();


                //update checklist
                await UaucReportCheckListHelper.CreateUpdateUAUCReportCheckList(unitOfWork, _signInManager, queryChecklist, enterpriseId, request.Id, request.lstCheckList);

                // update activity
                if (request.ActivityIds != null && request.ActivityIds.Any())
                {
                    await UaucReportActivityHelper.CreateUpdateUAUCReportActivity(unitOfWork, _signInManager, enterpriseId, request.Id, request.ActivityIds, request.lstActivity);
                    var listActivityNames = unitOfWork.MDActivityRepository.GetQuery(d => request.ActivityIds.Contains(d.Id)).Select(d => d.Name).ToList();
                    if (listActivityNames.Any())
                        entity.ActivityNames = $";{string.Join("; ", listActivityNames)};";
                }
                else
                {
                    entity.ActivityNames = null;
                }

                //update role and enterprise for insertedby
                var roleReporter = await _roleManager.FindByNameAsync(Constant.UserRole.UAUCReporter);

                if (inserter != null)
                {
                    var insertedById = inserter.Id;
                    var isInRole = await _userManager.IsInRoleAsync(insertedById, roleReporter.Name);

                    if (!isInRole)
                    {
                        await UserHelper.AddUserRole(unitOfWork, insertedById, roleReporter.Name);
                    }

                    await UserHelper.AddEnterpriseUserMapping(unitOfWork, insertedById, enterpriseId);
                    if (request.LocationId != null)
                    {
                        await UserHelper.AddRoleGroupPropertyUserMappingLocation(unitOfWork,
                            Constant.UserRole.UAUCReporter, insertedById, enterpriseId, request.LocationId.Value);
                    }

                    await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCReporter,
                        insertedById, enterpriseId, true);
                }

                //update role and enterprise for endorserid
                var role = await _roleManager.FindByNameAsync(Constant.UserRole.UAUCEndorser);

                if (endorser != null)
                {
                    var endorserId = endorser.Id;
                    var isInRole = await _userManager.IsInRoleAsync(endorserId, role.Name);

                    if (!isInRole)
                    {
                        await UserHelper.AddUserRole(unitOfWork, endorserId, role.Name);
                    }

                    await UserHelper.AddEnterpriseUserMapping(unitOfWork, endorserId, enterpriseId);
                    if (request.LocationId != null && endorser.UserName.ToLower() != "searah\\")
                    {
                        await UserHelper.AddRoleGroupPropertyUserMappingLocation(unitOfWork,
                            Constant.UserRole.UAUCEndorser, endorserId, enterpriseId, request.LocationId.Value);
                    }

                    await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCEndorser,
                        endorserId, enterpriseId, true);
                }
                //update role and enterprise for resumptionAuthorityid
                var roleResumptionAuthority = await _roleManager.FindByNameAsync(Constant.UserRole.UAUCResumptionAuthority);

                if (resumptionAuthority != null)
                {
                    var resumptionAuthorityId = resumptionAuthority.Id;

                    var isInRole = await _userManager.IsInRoleAsync(resumptionAuthorityId, roleResumptionAuthority.Name);

                    if (!isInRole)
                    {
                        await UserHelper.AddUserRole(unitOfWork, resumptionAuthorityId, roleResumptionAuthority.Name);
                    }

                    await UserHelper.AddEnterpriseUserMapping(unitOfWork, resumptionAuthorityId, enterpriseId);
                    if (request.LocationId != null && resumptionAuthority.UserName.ToLower() != "searah\\")
                    {
                        await UserHelper.AddRoleGroupPropertyUserMappingLocation(unitOfWork,
                            Constant.UserRole.UAUCResumptionAuthority, resumptionAuthorityId, enterpriseId, request.LocationId.Value);
                    }

                    await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCResumptionAuthority,
                        resumptionAuthorityId, enterpriseId, true);
                }

                var wfBase = new WorkflowConfigurationBase(_componentContext);
                await wfBase.StateInvokedManually(
                    WorkflowConfigurationConstant.WorkflowName.UAUCReport, request.Status, entity.Id,
                    new WorkflowExecutionParam
                    {
                        UpdatingData = entity,
                        Title = entity.Observation,
                        ReferenceNo = entity.ReportNo,
                        RecordId = entity.Id,
                        IsIntegration = true,
                        UserRemark = request.WorkflowRemark,
                        TriggerByDisplayName = inserter != null && !string.IsNullOrEmpty(inserter.DisplayName)
                            ? inserter.DisplayName
                            : request.InsertedByName,
                        OnPostCommandExecution = (recordId, wfCommand, state) =>
                        {
                            entity.Status = state.DisplayName;
                            return "";
                        }
                    });
                await unitOfWork.SaveChangesAsync();
                return entity;
            }

            return new UAUCReport();
        }

        private async Task<UAUCReport> UpdateUaucReport(UAUCReportIntegrationModel request, bool isUpdateRunningNumber = false)
        {
            var entity = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.Id);

            var endorser = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == request.EndorserUserName).FirstOrDefaultAsync();

            if (request.EndorserUserName != null)
            {

                if (endorser == null)
                {
                    var endorserUserName = StringFormatHelper.AddCredentialSource(request.EndorserUserName);
                    endorser = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == endorserUserName).FirstOrDefaultAsync();
                }
            }
            else
            {
                endorser = null;
            }

            var resumptionAuthority = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == request.ResumptionAuthorityUserName).FirstOrDefaultAsync();

            if (request.ResumptionAuthorityUserName != null)
            {
                if (resumptionAuthority == null)
                {
                    var resumptionAuthorityUserName = StringFormatHelper.AddCredentialSource(request.ResumptionAuthorityUserName);
                    resumptionAuthority = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == resumptionAuthorityUserName).FirstOrDefaultAsync();
                }
            }
            else
            {
                resumptionAuthority = null;
            }

            var updaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
            var updater = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == updaterUserName).FirstOrDefaultAsync();
            if (updater == null)
            {
                updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
            }



            var enterpriseId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Where(c => c.UhseTenantId == request.TenantId)
                .Select(d => d.Id).FirstOrDefaultAsync();

            var levelId = await unitOfWork.EnumerationRepository.GetQuery()
                .Where(e => e.Name.Equals("Level"))
                .Select(d => d.Id).FirstOrDefaultAsync();

            var levelEnumId = await unitOfWork.EnumerationItemRepository.GetQuery()
                .Where(e => e.Name == request.LevelName && e.EnumerationId == levelId).Select(x => x.Id)
                .FirstOrDefaultAsync();


            if (enterpriseId == null)
                throw new ArgumentException(Constant.ErrorFromServer + "Can not detect enterprise. Please try again!");

            if (entity != null)
            {
                var queryChecklist = unitOfWork.MDCheckListRepository.GetQuery().Where(c => c.Type != null && c.ParentId != null && c.Parent != null && c.IsActive);
                #region update

                entity.IsSubmitOwnReport = request.IsSubmitOwnReport;
                entity.TypeOfSubmission = request.IsSubmitOwnReport
                    ? Constant.UAUC.SubmitReportType.SubmitOwnReport
                    : Constant.UAUC.SubmitReportType.SubmitOnBehalf;
                entity.IsRegisteredUser = request.IsRegisteredUser;
                entity.Department = request.Department;
                entity.ObservationDateTime = request.ObservationDateTime.Value;
                entity.ExactLocation = request.ExactLocation;
                entity.Observation = request.Observation;
                entity.HazardDescription = request.HazardDescription;
                entity.IsNearMiss = request.IsNearMiss;
                entity.CorrectionImmediateAction = request.CorrectionImmediateAction;
                entity.CorrectionImmediateActionStatusId = Guid.Empty;
                entity.EndorserUserName = request.EndorserUserName;
                entity.EndorserUserId = endorser != null ? (Guid?)endorser.Id : null;
                entity.ResumptionAuthorityId = resumptionAuthority != null ? (Guid?)resumptionAuthority.Id : null;
                entity.HasSubmittedAllFindings = request.HasSubmittedAllFindings;
                entity.IsProcessSafety = request.IsProcessSafety;
                entity.StopWork = request.StopWork;
                entity.ActionTaken = request.ActionTaken;
                entity.CompanyId = request.CompanyId;
                entity.SponsoringDepartmentId = request.SponsoringDepartmentId;
                entity.IsExternalReporter = request.IsExternalReporter;
                entity.MDEnterpriseId = enterpriseId;
                entity.UpdatedAt = request.UpdatedAt;
                entity.UpdatedById = updater != null ? updater.Id : Guid.Empty;
                entity.NumberOfPeopleObserved = request.PeopleObservation;
                entity.ActivityPerformedBy = request.ActivityPerformed;
                entity.Remark = request.RemarkActivity;
                entity.Company = request.CompanyActivityPerformedBy;
                entity.PtwNumber = request.PtwNumber;
                entity.PtwRelated = request.PtwRelated;
                entity.IsProcessArea = request.IsProcessArea;

                try
                {

                    if (entity.InsertedById == Guid.Empty)
                    {
                        var inserterUserName = StringFormatHelper.AddCredentialSource(request.InsertedByName);
                        var inserter = await unitOfWork.UserRepository.GetQuery()
                            .Where(a => a.UserName == inserterUserName).FirstOrDefaultAsync();
                        if (inserter == null)
                        {
                            inserter = await unitOfWork.UserRepository.GetQuery()
                                .Where(a => a.UserName == request.InsertedByName).FirstOrDefaultAsync();

                            if (inserter == null)
                            {
                                var userInformationRequest = ApiHelper.Get(HseApiUrl + "GetUserInformation" + "?userName=" +
                                                                           request.InsertedByName + "&tenantId=" +
                                                                           request.TenantId);

                                if (userInformationRequest.IsSuccessStatusCode)
                                {
                                    var userData = userInformationRequest.Content.ReadAsAsync<UAUCIntegrationModel>().Result;

                                    foreach (var userItem in userData.ListUserProfileIntegration)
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

                                            if (!existUser)
                                            {
                                                var result = await CreateUserIntegrationProfile(userItem);
                                            }
                                        }
                                        catch (Exception ex)
                                        {

                                        }
                                    }

                                }
                            }
                        }
                        if (inserter != null)
                        {
                            entity.InsertedById = inserter.Id;
                        }
                    }
                }
                catch
                {
                    // ignored
                }


                if (levelEnumId != Guid.Empty)
                {
                    entity.LevelId = levelEnumId;
                }

                if (!string.IsNullOrEmpty(request.MDSWACategoryName))
                {
                    var mdSwaCategory = unitOfWork.MDSWACategoryRepository.GetQuery().FirstOrDefault(c => c.Name.Equals(request.MDSWACategoryName));
                    if (mdSwaCategory != null)
                    {
                        entity.MDSWACategoryId = mdSwaCategory.Id;
                    }
                }


                if (request.IsSubmitOwnReport)
                {
                    entity.Reporter = request.Reporter;
                    entity.ReporterId = entity.InsertedById;
                    entity.Department = string.Empty;
                }

                if (!request.IsSubmitOwnReport && request.IsRegisteredUser)
                {
                    var reporterUserName = StringFormatHelper.AddCredentialSource(request.Reporter);
                    var reporterUser = await unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == reporterUserName).FirstOrDefaultAsync();

                    if (reporterUser == null)
                    {
                        reporterUser = await unitOfWork.UserRepository.GetQuery()
                            .Where(a => a.UserName == request.Reporter).FirstOrDefaultAsync();
                    }
                    if (reporterUser != null)
                    {
                        entity.ReporterId = reporterUser.Id;
                        entity.Reporter = reporterUser.DisplayName;
                    }
                }

                if (!request.IsSubmitOwnReport && !request.IsRegisteredUser)
                {
                    entity.Reporter = request.Reporter;
                    entity.ReporterId = null;
                }

                if (request.LocationId != null)
                {
                    entity.LocationId = request.LocationId;
                    //var mdEnterprisePdtId = unitOfWork.MDLocationRepository.GetQuery()
                    //                    .Where(l => l.Id == request.LocationId)
                    //                    .Select(l => l.MDEnterprisePdtId).FirstOrDefault();
                    //entity.MDEnterprisePdtId = mdEnterprisePdtId;
                }

                entity.IsUnsafeAct = request.IsUnsafeAct;
                entity.IsUnsafeCondition = request.IsUnsafeCondition;
                entity.IsSafeAct = request.IsSafeAct;

                // Update Hazard Classification
                entity.HazardClassification = string.Join("; ", request.HazardClassification);

                if (request.lstCheckList != null)
                {
                    var lstChecklistIds = request.lstCheckList.Select(t => t.CheckListId).ToList();
                    var lstChecklistNames = unitOfWork.MDCheckListRepository.GetQuery()
                        .Where(t => lstChecklistIds.Contains(t.Id)).Select(t => t.Name).OrderBy(t => t).ToList();

                    entity.Checklist = string.Join(";", lstChecklistNames);
                }

                #endregion

                unitOfWork.UAUCReportRepository.UpdateWithoutLog(entity);
                //update checklist
                await UaucReportCheckListHelper.CreateUpdateUAUCReportCheckList(unitOfWork, _signInManager, queryChecklist, enterpriseId, request.Id, request.lstCheckList);

                // update activity
                if (request.ActivityIds != null && request.ActivityIds.Any())
                {
                    await UaucReportActivityHelper.CreateUpdateUAUCReportActivity(unitOfWork, _signInManager, enterpriseId, request.Id, request.ActivityIds, request.lstActivity);
                }

                //update role and enterprise for endorserid
                var role = await _roleManager.FindByNameAsync(Constant.UserRole.UAUCEndorser);

                if (endorser != null)
                {
                    var endorserId = endorser.Id;
                    var isInRole = await _userManager.IsInRoleAsync(endorserId, role.Name);

                    if (!isInRole)
                    {
                        await UserHelper.AddUserRole(unitOfWork, endorserId, role.Name);
                    }

                    await UserHelper.AddEnterpriseUserMapping(unitOfWork, endorserId, enterpriseId);

                    if (request.LocationId != null && endorser.UserName.ToLower() != "searah\\")
                    {
                        await UserHelper.AddRoleGroupPropertyUserMappingLocation(unitOfWork,
                            Constant.UserRole.UAUCEndorser, endorserId, enterpriseId, request.LocationId.Value);
                    }
                }

                //update role and enterprise for resumptionAuthorityid
                var roleResumptionAuthority = await _roleManager.FindByNameAsync(Constant.UserRole.UAUCResumptionAuthority);

                if (resumptionAuthority != null)
                {
                    var resumptionAuthorityId = resumptionAuthority.Id;

                    var isInRole = await _userManager.IsInRoleAsync(resumptionAuthorityId, roleResumptionAuthority.Name);

                    if (!isInRole)
                    {
                        await UserHelper.AddUserRole(unitOfWork, resumptionAuthorityId, roleResumptionAuthority.Name);
                    }

                    await UserHelper.AddEnterpriseUserMapping(unitOfWork, resumptionAuthorityId, enterpriseId);
                    if (request.LocationId != null && resumptionAuthority.UserName.ToLower() != "searah\\")
                    {
                        await UserHelper.AddRoleGroupPropertyUserMappingLocation(unitOfWork,
                            Constant.UserRole.UAUCResumptionAuthority, resumptionAuthorityId, enterpriseId, request.LocationId.Value);
                    }
                }

                var wfBase = new WorkflowConfigurationBase(_componentContext);
                await wfBase.StateInvokedManually(
                    WorkflowConfigurationConstant.WorkflowName.UAUCReport, request.Status, entity.Id,
                    new WorkflowExecutionParam
                    {
                        UpdatingData = entity,
                        Title = entity.Observation,
                        ReferenceNo = entity.ReportNo,
                        RecordId = entity.Id,
                        IsIntegration = true,
                        UserRemark = request.WorkflowRemark,
                        TriggerByDisplayName = updater != null && !string.IsNullOrEmpty(updater.DisplayName)
                            ? updater.DisplayName
                            : request.UpdatedByName,
                        OnPostCommandExecution = (recordId, wfCommand, state) =>
                        {
                            entity.Status = state.DisplayName;
                            return "";
                        }
                    });

                await unitOfWork.SaveChangesAsync();
                return entity;
            }
            return new UAUCReport();
        }

        #endregion
    }
}
