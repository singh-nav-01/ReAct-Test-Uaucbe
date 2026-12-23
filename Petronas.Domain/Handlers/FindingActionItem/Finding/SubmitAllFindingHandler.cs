using Autofac;
using AutoMapper;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.FindingActionItem;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models.Workflow;
using Petronas.Domain.ViewModel.FindingActionItem;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem
{
    public class SubmitAllFindingHandler : BaseHandler, ICommandHandler<SubmitAllFindingCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        public SubmitAllFindingHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext,
            IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
        }

        public bool Execute(SubmitAllFindingCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(SubmitAllFindingCommand request)
        {
            var query = unitOfWork.FindingRepository.GetQuery().Where(x => x.UAUCReportId == request.UAUCReportId);
            var report = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.UAUCReportId);
            var locationName = report != null ? report.Location.Name : string.Empty;
            var exactLocation = report != null ? report.ExactLocation : string.Empty;
            var uaucReport = unitOfWork.UAUCReportRepository.GetQuery();
            var workflowInstanceQuery = unitOfWork.WorkflowInstanceRepository.GetQuery();
            var workflowStateQuery = unitOfWork.WorkflowStateRepository.GetQuery();
            var joinedQuery = from q in query
                              join w in workflowInstanceQuery on q.Id equals w.RecordId
                              join s in workflowStateQuery on w.WorkflowStateId equals s.Id
                              join u in uaucReport on q.UAUCReportId equals u.Id
                              select new FindingViewModel()
                              {
                                  Id = q.Id,
                                  Status = s.DisplayName,
                                  FindingDetails = q.FindingDetails,
                                  RunningNumber = q.RunningNumber,
                                  UAUCReportId = q.UAUCReportId,
                                  UAUCReportNo = u.ReportNo,
                              };
            var findings = joinedQuery
                .Where(c => c.Status == Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Draft
                            || c.Status == Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Open)
                .ToList();
            foreach (var finding in findings)
            {
                var findingFirst = await unitOfWork.FindingRepository.GetByIdAsync(finding.Id);

                if (finding.Status == Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Open)
                {
                    var actionItemRepository =
                        unitOfWork.ActionItemRepository.GetQuery(c => c.FindingId == findingFirst.Id);
                    if (actionItemRepository.Any())
                    {
                        var joinedQueryActionItem = from q in actionItemRepository
                                                    join w in workflowInstanceQuery on q.Id equals w.RecordId
                                                    join s in workflowStateQuery on w.WorkflowStateId equals s.Id
                                                    join u in uaucReport on q.UAUCReportId equals u.Id
                                                    select new ActionItemViewModel()
                                                    {
                                                        Id = q.Id,
                                                        ActionStatus = s.DisplayName,
                                                        ActionDescription = q.ActionDescription,
                                                        RunningNumber = q.RunningNumber,
                                                        UAUCReportId = q.UAUCReportId,
                                                        UAUCReportNo = u.ReportNo
                                                    };
                        var actionitems = joinedQueryActionItem
                            .Where(c => c.ActionStatus == Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.Draft)
                            .ToList();
                        foreach (var actionitem in actionitems)
                        {
                            var actionitemFirst = await unitOfWork.ActionItemRepository.GetByIdAsync(actionitem.Id);
                            var enumerationItem =
                                await unitOfWork.EnumerationItemRepository.GetByIdAsync(actionitemFirst
                                    .CompletionStatusId);
                            string actionState = Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionSubmitted;
                            if (enumerationItem != null &&
                                enumerationItem.Name.Equals(Constant.UAUC.EnumerationItemName.ActionCompletionStatus
                                    .Completed))
                            {
                                actionState = Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus
                                    .ActionPendingVerification;
                            }

                            var updatingData = Mapper.Map<ActionItemWorkflowModel>(actionitemFirst);
                            updatingData.FindingDetails = finding.FindingDetails;
                            updatingData.Location = locationName;
                            updatingData.ExactLocation = exactLocation;
                            updatingData.DueDateDisplay = actionitemFirst.DueDate.ToString(Constant.DateFormat);

                            var wfBaseActionItem = new WorkflowConfigurationBase(_componentContext);
                            await wfBaseActionItem.StateInvokedManually(
                                WorkflowConfigurationConstant.WorkflowName.UAUCActionItem, actionState,
                                actionitemFirst.Id, new WorkflowExecutionParam
                                {
                                    RecordId = actionitemFirst.Id,
                                    UpdatingData = updatingData,
                                    Title = actionitemFirst.ActionDescription,
                                    Duedate = actionitemFirst.DueDate,
                                    ReferenceNo = AutoGenerateHelper.GetTitleByUaucNumber(
                                        Constant.UAUC.ReferenceNoFormat.ActionItemNo, actionitem.UAUCReportNo,
                                        actionitemFirst.RunningNumber),
                                    OnPostCommandExecution = (recordId, wfCommand, state) =>
                                    {
                                        actionitemFirst.Status = state.DisplayName;
                                        return "";
                                    }
                                });

                            unitOfWork.ActionItemRepository.IntegrationJobLog(Constant.TableName.ActionItem,
                                actionitemFirst.Id);
                        }
                    }
                }
                else
                {
                    var wfBase = new WorkflowConfigurationBase(_componentContext);
                    await wfBase.StateInvokedManually(WorkflowConfigurationConstant.WorkflowName.UAUCFinding,
                        Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Open, findingFirst.Id,
                        new WorkflowExecutionParam
                        {
                            RecordId = findingFirst.Id,
                            UpdatingData = findingFirst,
                            Title = findingFirst.FindingDetails,
                            ReferenceNo = AutoGenerateHelper.GetTitleByUaucNumber(
                                Constant.UAUC.ReferenceNoFormat.FindingNo, finding.UAUCReportNo,
                                findingFirst.RunningNumber),
                            OnPostCommandExecution = (recordId, wfCommand, state) =>
                            {
                                findingFirst.Status = state.DisplayName;
                                return "";
                            }
                        });

                    unitOfWork.FindingRepository.IntegrationJobLog(Constant.TableName.Finding, findingFirst.Id);

                    var actionItemRepository = unitOfWork.ActionItemRepository.GetQuery(c => c.FindingId == findingFirst.Id);
                    if (actionItemRepository.Any())
                    {
                        var joinedQueryActionItem = from q in actionItemRepository
                                                    join w in workflowInstanceQuery on q.Id equals w.RecordId
                                                    join s in workflowStateQuery on w.WorkflowStateId equals s.Id
                                                    join u in uaucReport on q.UAUCReportId equals u.Id
                                                    select new ActionItemViewModel()
                                                    {
                                                        Id = q.Id,
                                                        ActionStatus = s.DisplayName,
                                                        ActionDescription = q.ActionDescription,
                                                        RunningNumber = q.RunningNumber,
                                                        UAUCReportId = q.UAUCReportId,
                                                        UAUCReportNo = u.ReportNo
                                                    };
                        var actionitems = joinedQueryActionItem
                                        .Where(c => c.ActionStatus == Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.Draft)
                                        .ToList();
                        foreach (var actionitem in actionitems)
                        {
                            var actionitemFirst = await unitOfWork.ActionItemRepository.GetByIdAsync(actionitem.Id);
                            var enumerationItem = await unitOfWork.EnumerationItemRepository.GetByIdAsync(actionitemFirst.CompletionStatusId);
                            string actionState = Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionSubmitted;
                            if (enumerationItem != null && enumerationItem.Name.Equals(Constant.UAUC.EnumerationItemName.ActionCompletionStatus.Completed))
                            {
                                actionState = Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionPendingVerification;
                            }

                            var updatingData = Mapper.Map<ActionItemWorkflowModel>(actionitemFirst);
                            updatingData.FindingDetails = finding.FindingDetails;
                            updatingData.Location = locationName;
                            updatingData.ExactLocation = exactLocation;
                            updatingData.DueDateDisplay = actionitemFirst.DueDate.ToString(Constant.DateFormatExcel);

                            var wfBaseActionItem = new WorkflowConfigurationBase(_componentContext);
                            await wfBaseActionItem.StateInvokedManually(WorkflowConfigurationConstant.WorkflowName.UAUCActionItem, actionState, actionitemFirst.Id, new WorkflowExecutionParam
                            {
                                RecordId = actionitemFirst.Id,
                                UpdatingData = updatingData,
                                Title = actionitemFirst.ActionDescription,
                                Duedate = actionitemFirst.DueDate,
                                ReferenceNo = AutoGenerateHelper.GetTitleByUaucNumber(Constant.UAUC.ReferenceNoFormat.ActionItemNo, actionitem.UAUCReportNo, actionitemFirst.RunningNumber),
                                OnPostCommandExecution = (recordId, wfCommand, state) =>
                                {
                                    actionitemFirst.Status = state.DisplayName;
                                    return "";
                                }
                            });

                            unitOfWork.ActionItemRepository.IntegrationJobLog(Constant.TableName.ActionItem, actionitemFirst.Id);
                        }
                    }
                }
            }

            var uaucFirst = uaucReport.FirstOrDefault(c => c.Id == request.UAUCReportId);
            if (uaucFirst != null)
            {
                uaucFirst.HasSubmittedAllFindings = true;
                unitOfWork.UAUCReportRepository.Update(uaucFirst);
            }

            await unitOfWork.SaveChangesAsync();
            return true;
        }

    }
}
