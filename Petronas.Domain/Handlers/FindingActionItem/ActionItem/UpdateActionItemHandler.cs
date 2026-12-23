using Autofac;
using AutoMapper;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.FindingActionItem;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models.Workflow;
using Petronas.Model.Entities;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem
{
    public class UpdateActionItemHandler : BaseHandler, ICommandHandler<ActionItemUpdateCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        private readonly PetronasUserManager _userManager;
        private readonly PetronasRoleManager _roleManager;
        public UpdateActionItemHandler(IPetronasHistoryTrackingUnitOfWork unitOfWork,
                        PetronasUserManager userManager,
                        IComponentContext componentContext,
                        PetronasRoleManager roleManager,
            IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
            _userManager = userManager;
            _roleManager = roleManager;

        }

        public bool Execute(ActionItemUpdateCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(ActionItemUpdateCommand request)
        {
            var actionParty = await UserHelper.GetOrCreateUserAd(unitOfWork, _signInManager, request.ActionPartyId, request.ActionPartyUserName,
            request.ActionPartyDisplayName, request.ActionPartyEmail, request.ActionPartyFirstName, request.ActionPartyLastName);

            var actionVerify = await UserHelper.GetOrCreateUserAd(unitOfWork, _signInManager, request.ActionVerifierId, request.ActionVerifyUserName,
             request.ActionVerifyDisplayName, request.ActionVerifyEmail, request.ActionVerifyFirstName, request.ActionVerifyLastName);

            var entity = await unitOfWork.ActionItemRepository.GetByIdAsync(request.Id);
            var uaucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.UAUCReportId);

            var uaucReportNo = uaucReport.ReportNo;
            var mdEnterpriseId = uaucReport.MDEnterpriseId;

            //TO DO ORCF.
            var selectedOrcFs = await unitOfWork.MDLocationRepository
              .GetQuery()
              .Where(x => request.ORCFIds.Contains(x.Id))
              .Select(x => x.Name)
              .ToListAsync();

            var selectedLocations = await unitOfWork.MDLocationRepository
                .GetQuery()
                .Where(x => request.LocationIds.Contains(x.Id))
                .Select(x => x.Name)
                .ToListAsync();

            var shareToExternalLocation = selectedOrcFs.Count == 0
                ? string.Empty
                : selectedOrcFs.Aggregate((current, next) => current + "; " + next);

            var shareToInternalLocation = selectedLocations.Count == 0
                ? string.Empty
                : selectedLocations.Aggregate((current, next) => current + "; " + next);

            if (entity != null)
            {
                await UpdateFinding(request);
                #region update
                entity.ActionDescription = request.ActionDescription;
                entity.ActionTypeId = request.ActionType;
                entity.DueDate = request.DueDate;
                entity.PriorityId = request.PriorityId;
                entity.ActionPartyId = actionParty.Id;
                entity.ActionPartyDepartmentId = request.ActionPartyDepartmentId;
                entity.ActionParty = UserHelper.UserNameWithoutDomain(actionParty.UserName);
                entity.ActionVerifierId = actionVerify.Id;
                entity.ActionVerifierDepartmentId = request.ActionVerifierDepartmentId;
                entity.ActionVerifier = UserHelper.UserNameWithoutDomain(actionVerify.UserName);
                entity.CompletionDate = request.CompletionDate;
                entity.CompletionStatusId = request.CompletionStatusId;
                entity.ReassignedActionPartyId = request.ReassignedActionPartyId;

                var enumerationItems = await unitOfWork.EnumerationItemRepository.GetQuery().Select(c => new
                {
                    Id = c.Id,
                    Name = c.Name
                }).ToListAsync();

                var completionStatus = enumerationItems.FirstOrDefault(c => c.Id == request.CompletionStatusId);
                if (completionStatus != null
                    && completionStatus.Name == Constant.UAUC.EnumerationItemName.ActionCompletionStatus.Completed)
                {
                    entity.CompletionRemark = request.CompletionRemark;
                }

                var actionItemType = unitOfWork.EnumerationItemRepository
                    .GetQuery()
                    .FirstOrDefault(x => x.Id == request.ActionType);
                if (actionItemType != null
                    && actionItemType.Name == Constant.UAUC.EnumerationItemName.ActionItemType.Preventive)
                {
                    entity.Recommendation = request.Recommendations;
                    UpdateActionItemRecommendedLocation(entity.Id, request.ORCFIds, true);
                    UpdateActionItemRecommendedLocation(entity.Id, request.LocationIds, false);
                    entity.ShareToExternalLocation = shareToExternalLocation;
                    entity.ShareToInternalLocation = shareToInternalLocation;
                }
                else
                {
                    entity.Recommendation = string.Empty;
                    entity.ShareToExternalLocation = string.Empty;
                    entity.ShareToInternalLocation = string.Empty;
                    DeleteActionItemRecommendedLocation(entity.Id);
                }

                //Add role user ActionParty
                if (entity.ActionPartyId.HasValue)
                {
                    var isInRoleActionParty = await _userManager.IsInRoleAsync(entity.ActionPartyId.Value, Constant.UserRole.UAUCActionParty);
                    if (!isInRoleActionParty)
                    {
                        await UserHelper.AddUserRole(unitOfWork, entity.ActionPartyId.Value, Constant.UserRole.UAUCActionParty);
                    }

                    await UserHelper.AddEnterpriseUserMapping(unitOfWork, entity.ActionPartyId.Value, mdEnterpriseId);
                    await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCActionParty, entity.ActionPartyId.Value, mdEnterpriseId);
                    UaucFunctionHelper.UpdateUserDepartment(unitOfWork, entity.ActionPartyId.Value, request.ActionPartyDepartmentId, mdEnterpriseId);
                }

                //Add role user ActionVerifier
                if (entity.ActionVerifierId.HasValue)
                {
                    var isInRoleActionParty = await _userManager.IsInRoleAsync(entity.ActionVerifierId.Value, Constant.UserRole.UAUCActionVerifier);
                    if (!isInRoleActionParty)
                    {
                        await UserHelper.AddUserRole(unitOfWork, entity.ActionVerifierId.Value, Constant.UserRole.UAUCActionVerifier);
                    }

                    await UserHelper.AddEnterpriseUserMapping(unitOfWork, entity.ActionVerifierId.Value, mdEnterpriseId);
                    await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCActionVerifier, entity.ActionVerifierId.Value, mdEnterpriseId);
                    UaucFunctionHelper.UpdateUserDepartment(unitOfWork, entity.ActionVerifierId.Value, request.ActionVerifierDepartmentId, mdEnterpriseId);
                }

                //core
                entity.UpdatedById = _signInManager.CurrentUserId;
                var uhseTenantId = unitOfWork.MDEnterpriseRepository.GetQuery(t => t.Id == mdEnterpriseId)
                    .Select(t => t.UhseTenantId).FirstOrDefault();
                if (uhseTenantId != Guid.Empty)
                {
                    unitOfWork.ActionItemRepository.Update(entity);
                }
                else
                {
                    unitOfWork.ActionItemRepository.UpdateWithoutLog(entity);
                }
                unitOfWork.DataContext.Container = _componentContext;
                await unitOfWork.SaveChangesAsync();

                #endregion
            }

            var updatingData = Mapper.Map<ActionItemWorkflowModel>(entity);
            updatingData.FindingDetails = request.FindingDetails;
            updatingData.Location = uaucReport.Location.Name;
            updatingData.ExactLocation = uaucReport.ExactLocation;
            updatingData.DueDateDisplay = entity.DueDate.ToString(Constant.DateFormat);

            var wfBase = new WorkflowConfigurationBase(_componentContext);
            await wfBase.Execute(new WorkflowExecutionParam
            {
                RecordId = entity.Id,
                CommandId = request.CommandId,
                UpdatingData = updatingData,
                Title = entity.ActionDescription,
                Duedate = entity.DueDate,
                ReferenceNo = AutoGenerateHelper.GetTitleByUaucNumber(Constant.UAUC.ReferenceNoFormat.ActionItemNo, uaucReportNo, entity.RunningNumber),
                OnPostCommandExecution = (recordId, wfCommand, state) =>
                {
                    entity.Status = state.DisplayName;
                    return "";
                }
            });
            unitOfWork.DataContext.Container = null;
            await unitOfWork.SaveChangesAsync();
            return true;
        }

        private void UpdateActionItemRecommendedLocation(Guid actionItemId,
            IEnumerable<Guid> locationIds, bool isORCF)
        {
            //delete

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

        private async Task UpdateFinding(ActionItemUpdateCommand request)
        {
            var finding = await unitOfWork.FindingRepository.GetByIdAsync(request.FindingId);
            if (finding != null)
            {
                finding.FindingCategoryId = request.FindingCategoryId;
                finding.FindingDetails = request.FindingDetails;
                unitOfWork.FindingRepository.Update(finding);
            }
        }
    }
}
