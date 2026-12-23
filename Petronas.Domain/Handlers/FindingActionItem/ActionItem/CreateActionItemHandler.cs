using Autofac;
using AutoMapper;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data;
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
    public class CreateActionItemHandler : BaseHandler, ICommandHandler<CreateActionItemCommand, Guid>
    {
        #region Properties

        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        private readonly PetronasUserManager _userManager;
        private readonly PetronasRoleManager _roleManager;
        private readonly IStorageUnitOfWork _storageUnitOfWork;
        #endregion

        #region Constructor

        public CreateActionItemHandler(IPetronasHistoryTrackingUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IComponentContext componentContext,
            PetronasRoleManager roleManager,
            IUserIdentity userIdentity,
            IApplicationSignInManager signInManager, IStorageUnitOfWork storageUnitOfWork) : base(unitOfWork, userManager, userIdentity)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
            _storageUnitOfWork = storageUnitOfWork;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        #endregion

        #region Methods

        public Guid Execute(CreateActionItemCommand request)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// <inheritdoc />
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public async Task<Guid> ExecuteAsync(CreateActionItemCommand request)
        {
            var actionParty = await UserHelper.GetOrCreateUserAd(unitOfWork, _signInManager, request.ActionPartyId, request.ActionPartyUserName,
              request.ActionPartyDisplayName, request.ActionPartyEmail, request.ActionPartyFirstName, request.ActionPartyLastName);

            var actionVerify = await UserHelper.GetOrCreateUserAd(unitOfWork, _signInManager, request.ActionVerifierId, request.ActionVerifyUserName,
             request.ActionVerifyDisplayName, request.ActionVerifyEmail, request.ActionVerifyFirstName, request.ActionVerifyLastName);

            var existing = await unitOfWork.ActionItemRepository.GetQuery().AnyAsync(c => c.Id == request.Id);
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


            if (!existing)
            {
                request.FindingId = request.FindingId == Guid.Empty ? Guid.NewGuid() : request.FindingId;
                await CreateFinding(request);

                var findingIds = unitOfWork.FindingRepository
                    .GetQuery()
                    .Where(x => x.UAUCReportId == request.UAUCReportId)
                    .Select(x => x.Id)
                    .ToList();
                var runningNumberList = unitOfWork.ActionItemRepository
                    .GetQuery()
                    .Where(x => x.UAUCReportId == request.UAUCReportId
                                && (findingIds.Contains(x.FindingId) || x.FindingId == request.FindingId))
                    .Select(x => x.RunningNumber)
                    .ToList();
                var runningNumber = runningNumberList.DefaultIfEmpty(0).Max() + 1;


                var entity = new Model.Entities.ActionItem
                {
                    Id = request.Id,
                    FindingId = request.FindingId,
                    UAUCReportId = request.UAUCReportId,
                    ActionTypeId = request.ActionType,
                    RunningNumber = runningNumber,
                    PriorityId = request.PriorityId,
                    ActionDescription = request.ActionDescription,
                    DueDate = request.DueDate,
                    RevisedDueDate = request.RevisedDueDate,
                    ActionPartyId = actionParty.Id,
                    ActionPartyDepartmentId = request.ActionPartyDepartmentId,
                    ActionParty = UserHelper.UserNameWithoutDomain(actionParty.UserName),
                    ReassignedActionPartyId = request.ReassignedActionPartyId,
                    ActionVerifierId = actionVerify.Id,
                    ActionVerifierDepartmentId = request.ActionVerifierDepartmentId,
                    ActionVerifier = UserHelper.UserNameWithoutDomain(actionVerify.UserName),
                    CompletionStatusId = request.CompletionStatusId,
                    CompletionDate = request.CompletionDate,
                    WorkflowInstanceId = Guid.Empty,
                    MDEnterpriseId = mdEnterpriseId,
                };

                var enumerationItems = await unitOfWork.EnumerationItemRepository.GetQuery().Select(c => new
                {
                    Id = c.Id,
                    Name = c.Name
                }).ToListAsync();

                var actionItemType = enumerationItems.FirstOrDefault(c => c.Id == request.ActionType);
                if (actionItemType != null
                    && actionItemType.Name == Constant.UAUC.EnumerationItemName.ActionItemType.Preventive)
                {
                    entity.Recommendation = request.Recommendations;
                    UpdateActionItemRecommendedLocation(entity.Id, request.ORCFIds, true);
                    UpdateActionItemRecommendedLocation(entity.Id, request.LocationIds, false);
                    entity.ShareToExternalLocation = shareToExternalLocation;
                    entity.ShareToInternalLocation = shareToInternalLocation;
                }

                var completionStatus = enumerationItems.FirstOrDefault(c => c.Id == request.CompletionStatusId);
                if (completionStatus != null
                    && completionStatus.Name == Constant.UAUC.EnumerationItemName.ActionCompletionStatus.Completed)
                {
                    entity.CompletionRemark = request.CompletionRemark;
                    entity.CompletionDate = DateTime.Now;
                }

                var otherActionParties = unitOfWork.ActionItemOtherActionPartyRepository
                    .GetQuery()
                    .Where(x => x.ActionItemId == entity.Id)
                    .Select(x => x.UserName)
                    .ToList();
                if (otherActionParties.Count != 0)
                {
                    entity.OtherActionParties = otherActionParties
                        .Aggregate((current, next) => current + ("; " + next));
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
                var uhseTenantId = unitOfWork.MDEnterpriseRepository.GetQuery(t => t.Id == mdEnterpriseId)
                    .Select(t => t.UhseTenantId).FirstOrDefault();
                if (uhseTenantId != Guid.Empty)
                {
                    unitOfWork.ActionItemRepository.Add(entity);
                }
                else
                {
                    unitOfWork.ActionItemRepository.AddWithoutLog(entity);
                }

                await unitOfWork.SaveChangesAsync();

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
                    ReferenceNo = AutoGenerateHelper.GetTitleByUaucNumber(Constant.UAUC.ReferenceNoFormat.ActionItemNo, uaucReportNo, runningNumber),
                    OnPostCommandExecution = (recordId, wfCommand, state) =>
                    {
                        entity.Status = state.DisplayName;
                        return "";
                    }
                });
                await unitOfWork.SaveChangesAsync();
            }
            return request.FindingId;
        }

        private void UpdateActionItemRecommendedLocation(Guid actionItemId,
            IEnumerable<Guid> locationIds, bool isOrcf)
        {
            if (locationIds.Any())
            {
                foreach (var locationId in locationIds)
                {
                    unitOfWork.ActionItemRecommendedLocationRepository.Add(new ActionItemRecommendedLocation
                    {
                        ActionItemId = actionItemId,
                        LocationId = locationId,
                        IsORCF = isOrcf
                    });
                }

            }
        }

        private async Task CreateFinding(CreateActionItemCommand request)
        {
            var entity = await unitOfWork.FindingRepository.GetByIdAsync(request.FindingId);
            var runningNumber = await unitOfWork.FindingRepository.GetQuery()
                .Where(x => x.UAUCReportId == request.UAUCReportId).CountAsync() + 1;
            var uaucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.UAUCReportId);
            var uaucReportNo = uaucReport.ReportNo;
            var mdEnterpriseId = uaucReport.MDEnterpriseId;


            if (entity == null)
            {
                entity = new Finding
                {
                    Id = request.FindingId,
                    RunningNumber = runningNumber,
                    FindingCategoryId = request.FindingCategoryId,
                    FindingDetails = request.FindingDetails,
                    UAUCReportId = request.UAUCReportId,
                    MDEnterpriseId = mdEnterpriseId,
                };
                unitOfWork.FindingRepository.Add(entity);
                await unitOfWork.SaveChangesAsync();
            }

            var wfBase = new WorkflowConfigurationBase(_componentContext);
            await wfBase.StateInvokedManually(Constant.UAUC.WorkflowConfigurationName.UAUCFinding,
                Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Draft, entity.Id, new WorkflowExecutionParam()
                {
                    RecordId = entity.Id,
                    CommandId = request.CommandId,
                    UpdatingData = entity,
                    Title = entity.FindingDetails,
                    ReferenceNo = AutoGenerateHelper.GetTitleByUaucNumber(Constant.UAUC.ReferenceNoFormat.FindingNo,
                        uaucReportNo, runningNumber),
                    OnPostCommandExecution = (recordId, wfCommand, state) =>
                    {
                        entity.Status = state.DisplayName;
                        //entity.WorkflowInstanceId = state.
                        return "";
                    }
                });

            await unitOfWork.SaveChangesAsync();
        }

        #endregion
    }
}