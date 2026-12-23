using IP.Products.Model.UAUCIntegration;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Domain.Helpers;
using Petronas.Model.Entities;
using Petronas.Model.Entities.Identity;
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

        #region OtherActionParty

        private async Task<bool> CreateOtherActionParty(ActionItemOtherActionPartyIntegrationModel request)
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

            var entity = new Model.Entities.ActionItemOtherActionParty
            {
                Id = request.Id,
                UserName = request.UserName,
                ActionItemId = request.ActionItemId,
                UserId = userId != Guid.Empty ? userId : Guid.Empty,
                IsDeleted = request.IsDeleted,
                InsertedAt = request.InsertedAt,
                InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty,
                UpdatedAt = request.UpdatedAt,
                UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty,
            };
            unitOfWork.ActionItemOtherActionPartyRepository.AddWithoutLog(entity);
            var mdEnterpriseId = enterpriseId;
            var actionItem = await unitOfWork.ActionItemRepository.GetByIdAsync(request.ActionItemId);
            if (actionItem != null)
            {
                mdEnterpriseId = actionItem.MDEnterpriseId;
                var otherActionParties = unitOfWork.ActionItemOtherActionPartyRepository
                .GetQuery()
                .Where(x => x.ActionItemId == request.ActionItemId)
                .Select(x => x.UserName)
                .AsEnumerable()
                .ToList();
                if (otherActionParties.Count != 0)
                {
                    actionItem.OtherActionParties = string.Join("; ", otherActionParties);
                }
                unitOfWork.ActionItemRepository.UpdateWithoutLog(actionItem);
            }
            await UserHelper.AddEnterpriseUserMapping(unitOfWork, userId, mdEnterpriseId);

            //Add role user Other Action Party
            if (userId != Guid.Empty)
            {
                var isInRoleActionParty = await _userManager.IsInRoleAsync(userId, Constant.UserRole.UAUCOtherActionParty);
                if (!isInRoleActionParty)
                {
                    await UserHelper.AddUserRole(unitOfWork, userId, Constant.UserRole.UAUCOtherActionParty);
                }

                await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCOtherActionParty, userId, enterpriseId, true);
            }

            await unitOfWork.SaveChangesAsync();

            return true;

        }

        private async Task<bool> UpdateOtherActionParty(ActionItemOtherActionPartyIntegrationModel request)
        {
            var entity = await unitOfWork.ActionItemOtherActionPartyRepository.GetQuery()
                .Where(a => a.Id == request.Id).FirstOrDefaultAsync();

            if (entity == null)
                return false;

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

            entity.ActionItemId = request.ActionItemId;
            entity.UserName = request.UserName;
            entity.UserId = userId != Guid.Empty ? userId : Guid.Empty;
            entity.InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty;
            entity.UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty;

            unitOfWork.ActionItemOtherActionPartyRepository.UpdateWithoutLog(entity);
            var mdEnterpriseId = enterpriseId;
            var actionItem = await unitOfWork.ActionItemRepository.GetByIdAsync(request.ActionItemId);
            if (actionItem != null)
            {
                mdEnterpriseId = actionItem.MDEnterpriseId;
                var otherActionParties = unitOfWork.ActionItemOtherActionPartyRepository
                .GetQuery()
                .Where(x => x.ActionItemId == request.ActionItemId)
                .Select(x => x.UserName)
                .AsEnumerable()
                .ToList();
                if (otherActionParties.Count != 0)
                {
                    actionItem.OtherActionParties = string.Join("; ", otherActionParties);
                }
                unitOfWork.ActionItemRepository.UpdateWithoutLog(actionItem);
            }
            await UserHelper.AddEnterpriseUserMapping(unitOfWork, userId, mdEnterpriseId);

            //Add role user Other Action Party
            if (userId != Guid.Empty)
            {
                var isInRoleActionParty = await _userManager.IsInRoleAsync(userId, Constant.UserRole.UAUCOtherActionParty);
                if (!isInRoleActionParty)
                {
                    await UserHelper.AddUserRole(unitOfWork, userId, Constant.UserRole.UAUCOtherActionParty);
                }

                await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCOtherActionParty, userId, enterpriseId, true);
            }

            await unitOfWork.SaveChangesAsync();

            return true;
        }

        #endregion

        #region ActionVerifier

        private async Task<bool> CreateActionVerifiers(ActionVerifiersIntegrationModel request)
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

            var entity = new Model.Entities.ActionVerifier
            {
                Id = request.Id,
                UserName = request.UserName,
                ActionItemId = request.ActionItemId,
                UserId = userId != Guid.Empty ? userId : Guid.Empty,
                IsDeleted = request.IsDeleted,
                InsertedAt = request.InsertedAt,
                InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty,
                UpdatedAt = request.UpdatedAt,
                UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty,
            };
            unitOfWork.ActionVerifierRepository.AddWithoutLog(entity);
            var mdEnterpriseId = enterpriseId;
            var actionItem = await unitOfWork.ActionItemRepository.GetByIdAsync(request.ActionItemId);
            if (actionItem != null)
            {
                mdEnterpriseId = actionItem.MDEnterpriseId;
            }
            await UserHelper.AddEnterpriseUserMapping(unitOfWork, userId, mdEnterpriseId);

            //Add role user Action Verifier
            if (userId != Guid.Empty)
            {
                var isInRoleActionVerifier = await _userManager.IsInRoleAsync(userId, Constant.UserRole.UAUCActionVerifier);
                if (!isInRoleActionVerifier)
                {
                    await UserHelper.AddUserRole(unitOfWork, userId, Constant.UserRole.UAUCActionVerifier);
                }

                await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCActionVerifier, userId, enterpriseId, true);
            }

            await unitOfWork.SaveChangesAsync();

            return true;

        }

        private async Task<bool> UpdateActionVerifiers(ActionVerifiersIntegrationModel request)
        {
            var entity = await unitOfWork.ActionItemOtherActionPartyRepository.GetQuery()
                .Where(a => a.Id == request.Id).FirstOrDefaultAsync();

            if (entity == null)
                return false;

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

            entity.ActionItemId = request.ActionItemId;
            entity.UserName = request.UserName;
            entity.UserId = userId != Guid.Empty ? userId : Guid.Empty;
            entity.InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty;
            entity.UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty;

            unitOfWork.ActionItemOtherActionPartyRepository.UpdateWithoutLog(entity);
            var mdEnterpriseId = enterpriseId;
            var actionItem = await unitOfWork.ActionItemRepository.GetByIdAsync(request.ActionItemId);
            if (actionItem != null)
            {
                mdEnterpriseId = actionItem.MDEnterpriseId;
            }
            await UserHelper.AddEnterpriseUserMapping(unitOfWork, userId, mdEnterpriseId);

            //Add role user Action Verifier
            if (userId != Guid.Empty)
            {
                var isInRoleActionParty = await _userManager.IsInRoleAsync(userId, Constant.UserRole.UAUCActionVerifier);
                if (!isInRoleActionParty)
                {
                    await UserHelper.AddUserRole(unitOfWork, userId, Constant.UserRole.UAUCActionVerifier);
                }

                await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCActionVerifier, userId, enterpriseId, true);
            }

            await unitOfWork.SaveChangesAsync();

            return true;
        }

        #endregion



        #region ActionItem

        private async Task<ActionItem> CreateActionItem(ActionItemIntegrationModel request)
        {
            var workflowState = string.Empty;
            var isActionItem = await unitOfWork.ActionItemRepository.GetQuery().AnyAsync(c => c.Id == request.Id);
            var uaucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.UAUCReportId);
            var enterpriseId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Where(c => c.UhseTenantId == request.TenantId)
                .Select(d => d.Id).FirstOrDefaultAsync();

            var InserterUserName = StringFormatHelper.AddCredentialSource(request.InsertedByName);
            var inserter = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == InserterUserName).FirstOrDefaultAsync();
            if (inserter == null)
            {
                inserter = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.InsertedByName).FirstOrDefaultAsync();
                if (inserter == null)
                {
                    inserter = GetDefaultUser();
                }
            }

            var UpdaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
            var updater = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == UpdaterUserName).FirstOrDefaultAsync();
            if (updater == null)
            {
                updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
                if (updater == null)
                {
                    updater = GetDefaultUser();
                }
            }

            var actionPartyAD = StringFormatHelper.AddCredentialSource(request.ActionParty);
            var actionParty = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == actionPartyAD).FirstOrDefaultAsync();
            if (actionParty != null)
            {
                request.ActionParty = actionParty.UserName;
            }

            var actionVerifierAd = StringFormatHelper.AddCredentialSource(request.ActionVerifier);
            var actionVerifier = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == actionVerifierAd).FirstOrDefaultAsync();
            if (actionVerifier != null)
            {
                request.ActionVerifier = actionVerifier.UserName;
            }

            var reassignedActionPartyAd = StringFormatHelper.AddCredentialSource(request.ReassignedActionParty);
            var reassignedActionParty = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == reassignedActionPartyAd).FirstOrDefaultAsync();
            if (reassignedActionParty != null)
            {
                request.ReassignedActionParty = reassignedActionParty.UserName;
            }

            var reassignmentApproverAd = StringFormatHelper.AddCredentialSource(request.ReassignmentApprover);
            var reassignmentApprover = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == reassignmentApproverAd).FirstOrDefaultAsync();
            if (reassignmentApprover != null)
            {
                request.ReassignmentApprover = reassignmentApprover.UserName;
            }

            var submittedBy = StringFormatHelper.RemoveTenant(request.SubmittedBy);

            if (enterpriseId == null)
                throw new ArgumentException(Constant.ErrorFromServer + "Can not detect enterprise. Please try again!");

            if (!isActionItem)
            {
                var lstUserName = new List<string>
                {
                    request.ActionVerifier,
                    request.ActionParty,
                    request.ReassignedActionParty,
                    request.ReassignmentApprover,
                    submittedBy
                };
                lstUserName = lstUserName.Where(t => !string.IsNullOrEmpty(t)).Distinct().ToList();
                var lstEnumeration = new List<string>
                {
                    request.CompletionStatus,
                    request.ActionTypeName
                };

                var lstUser = unitOfWork.UserRepository.GetQuery()
                    .Where(x => x.IsActive && !x.IsDeleted && lstUserName.Contains(x.UserName)).Select(x => new
                    {
                        x.Id,
                        x.UserName
                    }).ToDictionary(x => x.UserName, x => x.Id);

                var enumerationItems = await unitOfWork.EnumerationItemRepository
                    .GetQuery(x => lstEnumeration.Contains(x.Name) && x.IsActive && !x.IsDeleted).Select(c =>
                        new
                        {
                            c.Id,
                            c.Name
                        }).ToDictionaryAsync(x => x.Name, x => x.Id);

                var lstPriority = await unitOfWork.PriorityRepository.GetQuery(x => x.Name.Contains(request.PriorityName))
                    .Select(d => new
                    {
                        d.Id,
                        d.Name
                    }).ToDictionaryAsync(x => x.Name, x => x.Id);

                var actionPartyId = !string.IsNullOrEmpty(request.ActionParty)
                    ? lstUser.ContainsKey(request.ActionParty) ? lstUser[request.ActionParty] : Guid.Empty
                    : Guid.Empty;

                var reassignedActionPartyId = !string.IsNullOrEmpty(request.ReassignedActionParty)
                    ? lstUser.ContainsKey(request.ReassignedActionParty) ? lstUser[request.ReassignedActionParty] : Guid.Empty
                    : (Guid?)null;

                var actionVerifierId = !string.IsNullOrEmpty(request.ActionVerifier)
                    ? lstUser.ContainsKey(request.ActionVerifier) ? lstUser[request.ActionVerifier] : Guid.Empty
                    : Guid.Empty;

                var reassignmentApproverId = !string.IsNullOrEmpty(request.ReassignmentApprover)
                    ? lstUser.ContainsKey(request.ReassignmentApprover) ? lstUser[request.ReassignmentApprover] : Guid.Empty
                    : (Guid?)null;

                var actionTypeId = !string.IsNullOrEmpty(request.ActionTypeName)
                    ? enumerationItems.ContainsKey(request.ActionTypeName) ? enumerationItems[request.ActionTypeName] : Guid.Empty
                    : Guid.Empty;

                var completionStatusId = !string.IsNullOrEmpty(request.CompletionStatus)
                    ? enumerationItems.ContainsKey(request.CompletionStatus) ? enumerationItems[request.CompletionStatus] : Guid.Empty
                    : Guid.Empty;

                var priorityId = !string.IsNullOrEmpty(request.PriorityName)
                    ? lstPriority.ContainsKey(request.PriorityName) ? lstPriority[request.PriorityName] : Guid.Empty
                    : Guid.Empty;

                var submitById = !string.IsNullOrEmpty(submittedBy)
                    ? lstUser.ContainsKey(submittedBy) ? lstUser[submittedBy] : Guid.Empty
                    : (Guid?)null;

                var entity = new ActionItem
                {
                    Id = request.Id,
                    FindingId = request.FindingId,
                    UAUCReportId = request.UAUCReportId,
                    ReassignmentApproverId = reassignmentApproverId,
                    ActionTypeId = actionTypeId,
                    RunningNumber = request.RunningNumber,
                    PriorityId = priorityId,
                    ActionDescription = request.ActionDescription,
                    DueDate = request.DueDate,
                    RevisedDueDate = request.RevisedDueDate,
                    ActionPartyId = actionPartyId,
                    ReassignedActionPartyId = reassignedActionPartyId,
                    ActionVerifierId = actionVerifierId,
                    CompletionStatusId = completionStatusId,
                    CompletionDate = request.CompletionDate,
                    CompletionRemark = request.CompletionRemark,
                    ActionParty = request.ActionParty,
                    ActionVerifier = request.ActionVerifier,
                    ReassignedActionParty = request.ReassignedActionParty,
                    ReassignmentApprover = request.ReassignmentApprover,
                    WorkflowInstanceId = Guid.Empty,
                    MDEnterpriseId = enterpriseId,
                    SubmittedBy = submitById,
                    SubmittedDate = request.SubmittedDate,
                    InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty,
                    InsertedAt = request.InsertedAt,
                    UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty,
                    UpdatedAt = request.UpdatedAt,
                    HasApprovedRevisedDueDate = request.HasApprovedRevisedDueDate
                };

                if (!string.IsNullOrEmpty(request.ActionTypeName)
                    && request.ActionTypeName == Constant.UAUC.EnumerationItemName.ActionItemType.Preventive)
                {
                    entity.Recommendation = request.Recommendation;
                    UpdateActionItemRecommendedLocation(entity.Id, request.SelectedORCFIds, true);
                    UpdateActionItemRecommendedLocation(entity.Id, request.SelectedLocationIds, false);
                }

                var otherActionParties = unitOfWork.ActionItemOtherActionPartyRepository
               .GetQuery()
               .Where(x => x.ActionItemId == entity.Id)
               .Select(x => x.UserName)
               .AsEnumerable()
               .ToList();
                if (otherActionParties.Count != 0)
                {
                    entity.OtherActionParties = string.Join("; ", otherActionParties);
                }

                //Add role user ActionParty
                if (entity.ActionPartyId != Guid.Empty)
                {
                    var isInRoleActionParty = await _userManager.IsInRoleAsync(actionPartyId, Constant.UserRole.UAUCActionParty);
                    if (!isInRoleActionParty)
                    {
                        await UserHelper.AddUserRole(unitOfWork, actionPartyId, Constant.UserRole.UAUCActionParty);
                    }

                    await UserHelper.AddEnterpriseUserMapping(unitOfWork, actionPartyId, enterpriseId);
                    await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCActionParty, actionPartyId, enterpriseId, true);
                }

                //Add role user ActionVerifier
                if (entity.ActionVerifierId != Guid.Empty)
                {
                    var isInRoleActionParty = await _userManager.IsInRoleAsync(actionVerifierId, Constant.UserRole.UAUCActionVerifier);
                    if (!isInRoleActionParty)
                    {
                        await UserHelper.AddUserRole(unitOfWork, actionVerifierId, Constant.UserRole.UAUCActionVerifier);
                    }

                    await UserHelper.AddEnterpriseUserMapping(unitOfWork, actionVerifierId, enterpriseId);
                    await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCActionVerifier, actionVerifierId, enterpriseId, true);
                }

                //Add role user ReassignmentApprover
                if (entity.ReassignmentApproverId != Guid.Empty && entity.ReassignmentApproverId.HasValue)
                {
                    var isInRoleReassignmentApprover = await _userManager.IsInRoleAsync(reassignmentApproverId.Value, Constant.UserRole.UAUCReassignmentApprover);
                    if (!isInRoleReassignmentApprover)
                    {
                        await UserHelper.AddUserRole(unitOfWork, reassignmentApproverId.Value, Constant.UserRole.UAUCReassignmentApprover);
                    }

                    await UserHelper.AddEnterpriseUserMapping(unitOfWork, reassignmentApproverId.Value, enterpriseId);
                    await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCReassignmentApprover, reassignmentApproverId.Value, enterpriseId, true);
                }

                unitOfWork.ActionItemRepository.AddWithoutLog(entity);

                var wfBase = new WorkflowConfigurationBase(_componentContext);
                await wfBase.StateInvokedManually(
                    WorkflowConfigurationConstant.WorkflowName.UAUCActionItem, request.Status, entity.Id,
                    new WorkflowExecutionParam
                    {
                        UpdatingData = entity,
                        Title = entity.ActionDescription,
                        ReferenceNo = AutoGenerateHelper.GetTitleByUaucNumber(Constant.UAUC.ReferenceNoFormat.ActionItemNo, uaucReport.ReportNo, request.RunningNumber),
                        RecordId = entity.Id,
                        IsIntegration = true,
                        UserRemark = request.WorkflowRemark,
                        Duedate = entity.DueDate,
                        TriggerByDisplayName = !string.IsNullOrEmpty(inserter.DisplayName) ? inserter.DisplayName : request.InsertedByName,
                        OnPostCommandExecution = (recordId, wfCommand, state) =>
                        {
                            entity.Status = state.DisplayName;
                            return "";
                        }
                    });

                await unitOfWork.SaveChangesAsync();
                return entity;
            }

            return null;
        }

        private async Task<ActionItem> UpdateActionItem(ActionItemIntegrationModel request)
        {
            var workflowState = string.Empty;
            var entity = await unitOfWork.ActionItemRepository.GetByIdAsync(request.Id);

            var UpdaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
            var updater = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == UpdaterUserName).FirstOrDefaultAsync();
            if (updater == null)
            {
                updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
                if (updater == null)
                {
                    updater = GetDefaultUser();
                }
            }

            var actionPartyAD = StringFormatHelper.AddCredentialSource(request.ActionParty);
            var actionParty = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == actionPartyAD).FirstOrDefaultAsync();
            if (actionParty != null)
            {
                request.ActionParty = actionParty.UserName;
            }

            var actionVerifierAd = StringFormatHelper.AddCredentialSource(request.ActionVerifier);
            var actionVerifier = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == actionVerifierAd).FirstOrDefaultAsync();
            if (actionVerifier != null)
            {
                request.ActionVerifier = actionVerifier.UserName;
            }

            var reassignedActionPartyAd = StringFormatHelper.AddCredentialSource(request.ReassignedActionParty);
            var reassignedActionParty = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == reassignedActionPartyAd).FirstOrDefaultAsync();
            if (reassignedActionParty != null)
            {
                request.ReassignedActionParty = reassignedActionParty.UserName;
            }

            var reassignmentApproverAd = StringFormatHelper.AddCredentialSource(request.ReassignmentApprover);
            var reassignmentApprover = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == reassignmentApproverAd).FirstOrDefaultAsync();
            if (reassignmentApprover != null)
            {
                request.ReassignmentApprover = reassignmentApprover.UserName;
            }

            var submittedBy = StringFormatHelper.RemoveTenant(request.SubmittedBy);


            var uaucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.UAUCReportId);
            var enterpriseId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Where(c => c.UhseTenantId == request.TenantId)
                .Select(d => d.Id).FirstOrDefaultAsync();

            if (enterpriseId == null)
                throw new ArgumentException(Constant.ErrorFromServer + "Can not detect enterprise. Please try again!");

            if (entity != null)
            {
                #region update
                var lstUserName = new List<string>
                {
                    request.ActionVerifier,
                    request.ActionParty,
                    request.ReassignedActionParty,
                    request.ReassignmentApprover,
                    request.InsertedByName,
                    request.UpdatedByName,
                    submittedBy
                };
                lstUserName = lstUserName.Where(t => !string.IsNullOrEmpty(t)).Distinct().ToList();
                var lstEnumeration = new List<string>
                {
                    request.CompletionStatus,
                    request.ActionTypeName
                };

                var lstUser = unitOfWork.UserRepository.GetQuery()
                    .Where(x => x.IsActive && !x.IsDeleted && lstUserName.Contains(x.UserName)).Select(x => new
                    {
                        x.Id,
                        x.UserName
                    }).ToDictionary(x => x.UserName, x => x.Id);

                var enumerationItems = await unitOfWork.EnumerationItemRepository
                    .GetQuery(x => lstEnumeration.Contains(x.Name) && x.IsActive && !x.IsDeleted).Select(c =>
                        new
                        {
                            c.Id,
                            c.Name
                        }).ToDictionaryAsync(x => x.Name, x => x.Id);

                var lstPriority = await unitOfWork.PriorityRepository.GetQuery(x => x.Name.Contains(request.PriorityName))
                    .Select(d => new
                    {
                        d.Id,
                        d.Name
                    }).ToDictionaryAsync(x => x.Name, x => x.Id);

                var actionPartyId = !string.IsNullOrEmpty(request.ActionParty)
                    ? lstUser.ContainsKey(request.ActionParty) ? lstUser[request.ActionParty] : Guid.Empty
                    : Guid.Empty;

                var reassignedActionPartyId = !string.IsNullOrEmpty(request.ReassignedActionParty)
                    ? lstUser.ContainsKey(request.ReassignedActionParty) ? lstUser[request.ReassignedActionParty] : Guid.Empty
                    : (Guid?)null;

                var actionVerifierId = !string.IsNullOrEmpty(request.ActionVerifier)
                    ? lstUser.ContainsKey(request.ActionVerifier) ? lstUser[request.ActionVerifier] : Guid.Empty
                    : Guid.Empty;

                var reassignmentApproverId = !string.IsNullOrEmpty(request.ReassignmentApprover)
                    ? lstUser.ContainsKey(request.ReassignmentApprover) ? lstUser[request.ReassignmentApprover] : Guid.Empty
                    : (Guid?)null;

                var actionTypeId = !string.IsNullOrEmpty(request.ActionTypeName)
                    ? enumerationItems.ContainsKey(request.ActionTypeName) ? enumerationItems[request.ActionTypeName] : Guid.Empty
                    : Guid.Empty;

                var completionStatusId = !string.IsNullOrEmpty(request.CompletionStatus)
                    ? enumerationItems.ContainsKey(request.CompletionStatus) ? enumerationItems[request.CompletionStatus] : Guid.Empty
                    : Guid.Empty;

                var priorityId = !string.IsNullOrEmpty(request.PriorityName)
                    ? lstPriority.ContainsKey(request.PriorityName) ? lstPriority[request.PriorityName] : Guid.Empty
                    : Guid.Empty;

                var submitById = !string.IsNullOrEmpty(submittedBy)
                    ? lstUser.ContainsKey(submittedBy) ? lstUser[submittedBy] : Guid.Empty
                    : (Guid?)null;

                entity.ActionDescription = request.ActionDescription;
                entity.ActionTypeId = actionTypeId;
                entity.DueDate = request.DueDate;
                entity.PriorityId = priorityId;
                entity.ActionPartyId = actionPartyId;
                entity.ActionVerifierId = actionVerifierId;
                entity.CompletionDate = request.CompletionDate;
                entity.CompletionRemark = request.CompletionRemark;
                entity.CompletionStatusId = completionStatusId;
                entity.ReassignedActionPartyId = reassignedActionPartyId;
                entity.RevisedDueDate = request.RevisedDueDate;
                entity.RunningNumber = request.RunningNumber;
                entity.ReassignmentApproverId = reassignmentApproverId;
                entity.ActionParty = request.ActionParty;
                entity.ActionVerifier = request.ActionVerifier;
                entity.ReassignedActionParty = request.ReassignedActionParty;
                entity.ReassignmentApprover = request.ReassignmentApprover;
                entity.SubmittedBy = submitById;
                entity.SubmittedDate = request.SubmittedDate;
                entity.UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty;
                entity.UpdatedAt = request.UpdatedAt;
                entity.HasApprovedRevisedDueDate = request.HasApprovedRevisedDueDate;

                if (!string.IsNullOrEmpty(request.ActionTypeName)
                    && request.ActionTypeName == Constant.UAUC.EnumerationItemName.ActionItemType.Preventive)
                {
                    entity.Recommendation = request.Recommendation;
                    UpdateActionItemRecommendedLocation(entity.Id, request.SelectedORCFIds, true);
                    UpdateActionItemRecommendedLocation(entity.Id, request.SelectedLocationIds, false);
                }
                else
                {
                    entity.Recommendation = string.Empty;
                    DeleteActionItemRecommendedLocation(entity.Id);
                }

                //Add role user ActionParty
                if (entity.ActionPartyId != Guid.Empty)
                {
                    var isInRoleActionParty = await _userManager.IsInRoleAsync(actionPartyId, Constant.UserRole.UAUCActionParty);
                    if (!isInRoleActionParty)
                    {
                        await UserHelper.AddUserRole(unitOfWork, actionPartyId, Constant.UserRole.UAUCActionParty);
                    }

                    await UserHelper.AddEnterpriseUserMapping(unitOfWork, actionPartyId, enterpriseId);
                    await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCActionParty, actionPartyId, enterpriseId, true);
                }

                //Add role user ActionVerifier
                if (entity.ActionVerifierId != Guid.Empty)
                {
                    var isInRoleActionParty = await _userManager.IsInRoleAsync(actionVerifierId, Constant.UserRole.UAUCActionVerifier);
                    if (!isInRoleActionParty)
                    {
                        await UserHelper.AddUserRole(unitOfWork, actionVerifierId, Constant.UserRole.UAUCActionVerifier);
                    }

                    await UserHelper.AddEnterpriseUserMapping(unitOfWork, actionVerifierId, enterpriseId);
                    await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCActionVerifier, actionVerifierId, enterpriseId, true);
                }

                //Add role user ReassignmentApprover
                if (entity.ReassignmentApproverId != Guid.Empty && entity.ReassignmentApproverId.HasValue)
                {
                    var isInRoleReassignmentApprover = await _userManager.IsInRoleAsync(reassignmentApproverId.Value, Constant.UserRole.UAUCReassignmentApprover);
                    if (!isInRoleReassignmentApprover)
                    {
                        await UserHelper.AddUserRole(unitOfWork, reassignmentApproverId.Value, Constant.UserRole.UAUCReassignmentApprover);
                    }

                    await UserHelper.AddEnterpriseUserMapping(unitOfWork, reassignmentApproverId.Value, enterpriseId);
                    await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCReassignmentApprover, reassignmentApproverId.Value, enterpriseId, true);
                }

                unitOfWork.ActionItemRepository.UpdateWithoutLog(entity);

                var wfBase = new WorkflowConfigurationBase(_componentContext);
                await wfBase.StateInvokedManually(
                    WorkflowConfigurationConstant.WorkflowName.UAUCActionItem, request.Status, entity.Id,
                    new WorkflowExecutionParam
                    {
                        UpdatingData = entity,
                        Title = entity.ActionDescription,
                        ReferenceNo = AutoGenerateHelper.GetTitleByUaucNumber(Constant.UAUC.ReferenceNoFormat.ActionItemNo, uaucReport.ReportNo, entity.RunningNumber),
                        RecordId = entity.Id,
                        IsIntegration = true,
                        UserRemark = request.WorkflowRemark,
                        TriggerByDisplayName = !string.IsNullOrEmpty(updater.DisplayName) ? updater.DisplayName : request.UpdatedByName,
                        Duedate = entity.DueDate,
                        OnPostCommandExecution = (recordId, wfCommand, state) =>
                        {
                            entity.Status = state.DisplayName;
                            return "";
                        }
                    });

                await unitOfWork.SaveChangesAsync();
                return entity;
                #endregion
            }
            return new ActionItem();
        }

        private void UpdateActionItemRecommendedLocation(Guid actionItemId,
            IEnumerable<Guid> locationIds, bool isORCF)
        {
            if (locationIds.Any())
            {
                unitOfWork.ActionItemRecommendedLocationRepository.Delete(c => !locationIds.Contains(c.LocationId) && c.ActionItemId == actionItemId);

                foreach (var locationId in locationIds)
                {
                    var isadd = unitOfWork.ActionItemRecommendedLocationRepository.GetQuery().Any(c => c.LocationId == locationId && c.ActionItemId == actionItemId);
                    if (!isadd)
                    {
                        unitOfWork.ActionItemRecommendedLocationRepository.Add(new ActionItemRecommendedLocation
                        {
                            ActionItemId = actionItemId,
                            LocationId = locationId,
                            IsORCF = isORCF
                        });
                    }
                }

            }
        }

        private void DeleteActionItemRecommendedLocation(Guid actionItemId)
        {
            unitOfWork.ActionItemRecommendedLocationRepository.Delete(c => c.ActionItemId == actionItemId);
        }

        public ApplicationUser GetDefaultUser()
        {
            return unitOfWork.UserRepository.GetById(Guid.Empty);
        }

        #endregion

    }

}
