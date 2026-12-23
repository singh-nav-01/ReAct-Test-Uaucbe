using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Extensions;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.FindingActionItem;
using Petronas.Workflow.Base;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem
{
    public class GetActionItemByIdHandler : BaseHandler, ICommandHandler<GetByIdCommand, ActionItemViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;

        public GetActionItemByIdHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IComponentContext componentContext,
            IUserIdentity userIdentity,
            IApplicationSignInManager signInManager) :
            base(unitOfWork, userManager, userIdentity)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
        }

        public ActionItemViewModel Execute(GetByIdCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<ActionItemViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var recordId = request.Id;
            try
            {
                var entity = await unitOfWork.ActionItemRepository.GetByIdAsync(recordId);
                var submitter = Constant.System.SystemGeneratedOnSubmit;
                if (entity != null && entity.SubmittedBy.HasValue)
                {
                    submitter = await unitOfWork.UserRepository.GetQuery(t => t.Id == entity.SubmittedBy.Value)
                        .Select(t => t.DisplayName).FirstOrDefaultAsync();
                }

                var actionPartyName = string.Empty;
                if (entity != null && entity.ActionPartyId.HasValue)
                {
                    actionPartyName = await unitOfWork.UserRepository.GetQuery(t => t.Id == entity.ActionPartyId.Value)
                        .Select(t => t.DisplayName).FirstOrDefaultAsync();
                }

                if (entity != null)
                {
                    var result = new ActionItemViewModel()
                    {
                        Id = entity.Id,
                        ActionDescription = entity.ActionDescription,
                        ActionItemPriorityId = entity.PriorityId,
                        ActionPartyId = entity.ActionPartyId,
                        ActionPartyDepartmentId = entity.ActionPartyDepartmentId,
                        RunningNumber = entity.RunningNumber,
                        ActionVerifierId = entity.ActionVerifierId,
                        ActionVerifierDepartmentId = entity.ActionVerifierDepartmentId,
                        InsertedAt = entity.InsertedAt,
                        Recommendation = entity.Recommendation,
                        ActionPartyDisplayName = actionPartyName,
                        ActionType = entity.ActionTypeId,
                        ActionVerifierDisplayName = "",
                        CompletionDate = entity.CompletionDate,
                        DueDate = entity.DueDate,
                        FindingId = entity.FindingId,
                        RevisedDueDate = entity.RevisedDueDate,
                        CompletionStatusId = entity.CompletionStatusId,
                        CompletionRemark = entity.CompletionRemark,
                        LocationIds = null,
                        SelectedLocationIds = null,
                        SelectedORCFIds = null,
                        SubmittedByDisplayName = submitter,
                        SubmittedDateDisplay = entity.SubmittedDate != null
                            ? entity.SubmittedDate.Value.ConvertToLocalTimeString()
                            : Constant.System.SystemGeneratedOnSubmit,
                        SubmittedDateUtc = entity.SubmittedDate.HasValue ? entity.SubmittedDate.Value.ConvertToLocalTimeString() : string.Empty,
                        UAUCReportId = entity.UAUCReportId,
                        ReassignedActionPartyId = entity.ReassignedActionPartyId,
                        MDEnterpriseId = entity.MDEnterpriseId,
                        ReassignmentApproverId = entity.ReassignmentApproverId,
                    };

                    var locationIds = await unitOfWork.ActionItemRecommendedLocationRepository
                        .GetQuery()
                        .Where(c => c.ActionItemId == recordId)
                        .Select(c => c.LocationId)
                        .ToListAsync();

                    result.LocationIds = locationIds;

                    var uaucReport = await unitOfWork.UAUCReportRepository
                        .GetQuery()
                        .Where(c => c.Id == entity.UAUCReportId)
                        .Select(c => new
                        {
                            c.ReportNo,
                            c.EndorserUserId
                        }).FirstOrDefaultAsync();

                    result.UAUCReportNo = uaucReport.ReportNo;
                    result.EndorserId = uaucReport.EndorserUserId;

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

                    if (result != null)
                    {
                        var wfBase = new WorkflowConfigurationBase(_componentContext);
                        result.Workflow = await wfBase.GetWorkflowInformation(
                            WorkflowConfigurationConstant.WorkflowName.UAUCActionItem,
                            new Petronas.Workflow.Model.WorkflowParamBase()
                            {
                                RecordId = recordId,
                                UpdatingData = result
                            });
                        result.ActionStatus = result.Workflow.CurrentState;
                    }
                    return result;
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

    }
}
