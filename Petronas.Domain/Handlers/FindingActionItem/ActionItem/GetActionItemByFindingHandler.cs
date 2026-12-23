using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.FindingActionItem;
using Petronas.Domain.ViewModel.FindingActionItem;
using Petronas.Workflow.Base;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem
{
    public class GetActionItemByFindingHandler : BaseHandler, ICommandHandler<ActionItemSearchCommand, ActionItemViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;

        public GetActionItemByFindingHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IComponentContext componentContext,
            IUserIdentity userIdentity,
            IApplicationSignInManager signInManager) :
            base(unitOfWork, userManager, userIdentity)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
        }

        public ActionItemViewModel Execute(ActionItemSearchCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<ActionItemViewModel> ExecuteAsync(ActionItemSearchCommand request)
        {
            var recordId = request.Id;
            var uaucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.UAUCReportId.Value);
            var entity = await unitOfWork.ActionItemRepository.GetByIdAsync(request.Id);



            ActionItemViewModel result;


            if (entity != null)
            {
                var actionPartyName = entity.ActionPartyId != null
                ? (await unitOfWork.UserRepository.GetByIdAsync(entity.ActionPartyId.Value)) != null ? (await unitOfWork.UserRepository.GetByIdAsync(entity.ActionPartyId.Value)).DisplayName
                : null
                : null;
                result = new ActionItemViewModel()
                {
                    Id = entity.Id,
                    ActionDescription = entity.ActionDescription,
                    ActionItemPriorityId = entity.PriorityId,
                    ActionPartyId = entity.ActionPartyId,
                    RunningNumber = entity.RunningNumber,
                    ActionVerifierId = entity.ActionVerifierId,
                    InsertedAt = entity.InsertedAt,
                    Recommendation = entity.Recommendation,
                    ActionPartyDisplayName = actionPartyName,
                    ActionType = entity.ActionTypeId,
                    ActionVerifierDisplayName = "",
                    CompletionDate = entity.CompletionDate,
                    DueDate = entity.DueDate,
                    FindingId = entity.FindingId,
                    RevisedDueDate = entity.RevisedDueDate,
                    LocationIds = null,
                    SelectedLocationIds = null,
                    SelectedORCFIds = null,
                    SubmittedByDisplayName = "",
                    SubmittedDate = entity.SubmittedDate ?? DateTime.Now,
                    SubmittedDateDisplay = entity.SubmittedDate != null ? entity.SubmittedDate.Value.ToString("dd MMMM yyyy h:mm tt") : Constant.System.SystemGeneratedOnSubmit,
                    UAUCReportId = entity.UAUCReportId,
                    EndorserId = uaucReport.EndorserUserId,
                    CompletionStatusId = entity.CompletionStatusId,
                    CompletionRemark = entity.CompletionRemark,
                    ReassignedActionPartyId = entity.ReassignedActionPartyId,
                    MDEnterpriseId = entity.MDEnterpriseId,
                    ReassignmentApproverId = entity.ReassignmentApproverId,
                };

                var finding = await unitOfWork.FindingRepository.GetQuery(t => t.Id == entity.FindingId)
                    .Select(t => new { t.FindingCategoryId, t.FindingDetails, t.RunningNumber, t.Status })
                    .FirstOrDefaultAsync();
                if (finding != null)
                {
                    result.FindingCategoryId = finding.FindingCategoryId;
                    result.FindingDetails = finding.FindingDetails;
                    result.FindingRunningNumber = finding.RunningNumber;
                    result.FindingStatus = finding.Status;
                }

            }
            else
            {

                var enumeration = unitOfWork.EnumerationRepository.GetQuery(true)
                    .FirstOrDefault(c => c.Name.Equals(Constant.Enumeration.UAUCActionCompletionStatus));

                var enumerationItemOpen = unitOfWork.EnumerationItemRepository.GetQuery(true)
                    .FirstOrDefault(c => c.EnumerationId == enumeration.Id && c.Name == Constant.EnumerationItem.Open);

                result = new ActionItemViewModel()
                {
                    Id = recordId,
                    FindingId = request.FindingId,
                    UAUCReportId = request.UAUCReportId.Value,
                    ActionStatus = Constant.System.SystemGeneratedOnSave,
                    UAUCReportNo = Constant.System.SystemGeneratedOnSave,
                    SubmittedByDisplayName = Constant.System.SystemGeneratedOnSubmit,
                    SubmittedDateDisplay = Constant.System.SystemGeneratedOnSubmit,
                    EndorserId = uaucReport.EndorserUserId,
                    CompletionStatusId = enumerationItemOpen.Id,
                    LocationIds = new List<Guid>(),
                    FindingDetails = uaucReport.Observation,
                    MDEnterpriseId = uaucReport.MDEnterpriseId
                };

                var findingCategoryId = await unitOfWork.FindingRepository
                    .GetQuery(t => t.UAUCReportId == request.UAUCReportId).OrderBy(t => t.InsertedAt)
                    .Select(t => t.FindingCategoryId).FirstOrDefaultAsync();
                result.FindingCategoryId = findingCategoryId;
            }

            var wfBase = new WorkflowConfigurationBase(_componentContext);
            result.Workflow = await wfBase.GetWorkflowInformation(
                WorkflowConfigurationConstant.WorkflowName.UAUCActionItem,
                new Petronas.Workflow.Model.WorkflowParamBase()
                {
                    RecordId = recordId,
                    UpdatingData = result
                });

            return result;
        }

    }
}
