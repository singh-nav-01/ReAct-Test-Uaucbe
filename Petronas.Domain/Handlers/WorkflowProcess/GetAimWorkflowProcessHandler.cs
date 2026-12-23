using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.WorkflowProcess;
using Petronas.Domain.ViewModel.Common;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.WorkflowProcess
{
    public class GetAimWorkflowProcessHandler : BaseHandler, ICommandHandler<GetAimWorkflowProcessCommand, List<ProcessFlowItemViewModel>>
    {
        public GetAimWorkflowProcessHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public List<ProcessFlowItemViewModel> Execute(GetAimWorkflowProcessCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<List<ProcessFlowItemViewModel>> ExecuteAsync(GetAimWorkflowProcessCommand request)
        {
            var uaucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.RecordId);
            var uaucReportStatus = uaucReport != null
                                        ? uaucReport.Status
                                        : string.Empty;
            var uaucReportSubmission = GetObservationCompletion(uaucReportStatus);

            var findings = await unitOfWork.FindingRepository.GetQuery().Where(c => c.UAUCReportId == request.RecordId).Select(t => t.Status).ToListAsync();
            var findingSubmission = GetFindingCompletion(findings);

            var actionItems = await unitOfWork.ActionItemRepository.GetQuery().Where(c => c.UAUCReportId == request.RecordId).Select(t => t.Status).ToListAsync();
            var actionItemSubmission = GetActionCompletion(actionItems);

            var uaucReportClosure = GetReportClosure(uaucReportStatus);

            var listProcessFlowItem = new List<ProcessFlowItemViewModel>
                                        {
                                            uaucReportSubmission,
                                           findingSubmission,
                                            actionItemSubmission,
                                            uaucReportClosure
                                        };

            return listProcessFlowItem;
        }


        #region Private Methods

        private ProcessFlowItemViewModel GetObservationCompletion(string actionStatus)
        {
            return new ProcessFlowItemViewModel
            {
                Title = Constant.UAUC.WorkflowProcess.UAUCReportObservationCompletion,
                State = !string.IsNullOrEmpty(actionStatus)
                                    ? (int)(
                                                string.Compare(actionStatus, Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingEndorsement, StringComparison.OrdinalIgnoreCase) == 0
                                             || string.Compare(actionStatus, Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Endorsed, StringComparison.OrdinalIgnoreCase) == 0
                                             || string.Compare(actionStatus, Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingForApproval, StringComparison.OrdinalIgnoreCase) == 0
                                             || string.Compare(actionStatus, Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Approved, StringComparison.OrdinalIgnoreCase) == 0
                                             || string.Compare(actionStatus, Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Closed, StringComparison.OrdinalIgnoreCase) == 0
                                                ? Constant.UAUC.WorkflowProcessEnum.COMPLETED
                                                : string.Compare(actionStatus, Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Rejected, StringComparison.OrdinalIgnoreCase) == 0
                                                || actionStatus == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Cancelled
                                                ? Constant.UAUC.WorkflowProcessEnum.WARNING
                                                : Constant.UAUC.WorkflowProcessEnum.IN_PROGRESS
                                                )
                                     : (int)Constant.UAUC.WorkflowProcessEnum.NOT_STARTED
            };
        }

        private ProcessFlowItemViewModel GetFindingCompletion(List<string> findings)
        {
            int state = 0;

            if (findings.Any())
            {
                if (findings.Contains(Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Draft)
                    || findings.Contains(Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Open))
                {
                    state = (int)Constant.UAUC.WorkflowProcessEnum.IN_PROGRESS;
                }
                else
                {
                    state = (int)Constant.UAUC.WorkflowProcessEnum.COMPLETED;
                }
            }
            else
            {
                state = (int)Constant.UAUC.WorkflowProcessEnum.NOT_STARTED;
            }

            return new ProcessFlowItemViewModel
            {
                Title = Constant.UAUC.WorkflowProcess.FindingCompletion,
                State = state
            };
        }

        private ProcessFlowItemViewModel GetActionCompletion(List<string> actionItemStatus)
        {
            int state = 0;

            if (actionItemStatus.Any())
            {
                if (actionItemStatus.Contains(Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.Unverified)
                    || actionItemStatus.Contains(Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionCancelled))
                {
                    state = (int)Constant.UAUC.WorkflowProcessEnum.WARNING;
                }
                else if (actionItemStatus.Any(c => c == Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionVerified))
                {
                    state = (int)Constant.UAUC.WorkflowProcessEnum.COMPLETED;
                }
                else
                {
                    state = (int)Constant.UAUC.WorkflowProcessEnum.IN_PROGRESS;
                }
            }
            else
            {
                state = (int)Constant.UAUC.WorkflowProcessEnum.NOT_STARTED;
            }

            return new ProcessFlowItemViewModel
            {
                Title = Constant.UAUC.WorkflowProcess.ActionItemCompletion,
                State = state
            };
        }

        private ProcessFlowItemViewModel GetReportClosure(string actionStatus)
        {
            return new ProcessFlowItemViewModel
            {
                Title = Constant.UAUC.WorkflowProcess.ReportClosure,
                State = !string.IsNullOrEmpty(actionStatus)
                                    ? (int)(string.Compare(actionStatus, Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Closed, StringComparison.OrdinalIgnoreCase) == 0
                                    || actionStatus == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.ClosedDueToHipo
                                                ? Constant.UAUC.WorkflowProcessEnum.CLOSED
                                                : Constant.UAUC.WorkflowProcessEnum.NOT_STARTED
                                                )
                                     : (int)Constant.UAUC.WorkflowProcessEnum.NOT_STARTED
            };
        }

        #endregion
    }
}
