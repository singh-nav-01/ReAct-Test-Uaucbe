using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Extensions;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MyTask;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.MyTask;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Status = Petronas.Core.Common.Constant.UAUC.WorkflowStatus;

namespace Petronas.Domain.Services.Impl
{
    public class MyTaskService : BaseService, IMyTaskService
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IPetronasUnitOfWork _unitOfWork;
        public MyTaskService(ICommandProcessor commandProcessor, IApplicationSignInManager signInManager, IPetronasUnitOfWork unitOfWork) : base(commandProcessor)
        {
            _signInManager = signInManager;
            _unitOfWork = unitOfWork;
        }

        public Task<MyTaskCountViewModel> CountAsync(CountMyTaskCommand request)
        {
            return commandProcessor.ProcessAsync<CountMyTaskCommand, MyTaskCountViewModel>(request);
        }

        public Task<PaginatedResult<MyTasksViewModel>> SearchAsync(SearchMyTaskCommand request)
        {
            return commandProcessor.ProcessAsync<SearchMyTaskCommand, PaginatedResult<MyTasksViewModel>>(request);
        }

        public async Task<PaginatedResult<MyTaskRemindItemViewModel>> GetPendingItemsAsync(SearchCommand request)
        {
            var currentUserId = _signInManager.CurrentUserId;
            var uaucQuery = await _unitOfWork.UAUCReportRepository.GetQueryAsNoTracking(t =>
                (currentUserId == t.InsertedById &&
                 (t.Status == Status.UAUCReportWorkflowStatus.PendingEndorsement || t.Status ==
                     Status.UAUCReportWorkflowStatus.PendingForApproval)) ||
                (currentUserId == t.EndorserUserId ||
                 currentUserId == t.ResumptionAuthorityId) &&
                t.Status == Status.UAUCReportWorkflowStatus.Reverted).Select(t => new MyTaskRemindItemViewModel
                {
                    Id = t.Id,
                    Status = t.Status,
                    Ref = t.ReportNo,
                    SubmittedDate = t.SubmittedDate,
                    Title = t.Observation,
                    EndorserId = t.EndorserUserId,
                    ResumptionAuthorityId = t.ResumptionAuthorityId,
                    ReporterId = t.ReporterId,
                    UpdatedAt = t.UpdatedAt,
                    IsRecorsActionItem = false,
                    CountSendEmail = t.CountSendEmail,
                    SubmitDateSendEmail = t.SubmitDateSendEmail,
                }).ToListAsync();

            var actionItemQuery = await _unitOfWork.ActionItemRepository.GetQuery(t =>
                ((currentUserId == t.UAUCReport.EndorserUserId ||
                  currentUserId == t.UAUCReport.ResumptionAuthorityId) &&
                 (t.Status == Status.ActionItemWorkflowStatus.ActionSubmitted ||
                  t.Status == Status.ActionItemWorkflowStatus.PendingCancelledApproval)) ||
                (currentUserId == t.ActionPartyId &&
                 (t.Status == Status.ActionItemWorkflowStatus.PendingReassignActionPartyApproval ||
                  t.Status == Status.ActionItemWorkflowStatus.PendingRevisedDueDateApproval ||
                  t.Status == Status.ActionItemWorkflowStatus.ActionPendingVerification))).Select(t => new MyTaskRemindItemViewModel
                  {
                      Id = t.Id,
                      Status = t.Status,
                      Ref = t.UAUCReport.ReportNo,
                      SubmittedDate = t.SubmittedDate,
                      Title = t.ActionDescription,
                      ActionPartyId = t.ActionPartyId,
                      ActionVerifierId = t.ActionVerifierId,
                      RunningNumber = t.RunningNumber,
                      UpdatedAt = t.UpdatedAt,
                      IsRecorsActionItem = true,
                      FindingId = t.FindingId,
                      DueDate = t.DueDate,
                      CountSendEmail = t.CountSendEmail,
                      SubmitDateSendEmail = t.SubmitDateSendEmail,
                      //ReassignmentApproverId = t.ReassignmentApproverId,
                      EndorserId = t.UAUCReport.EndorserUserId,

                      StopWork = t.UAUCReport.StopWork,
                      LevelName = t.UAUCReport.Level.Name,
                      ResumptionAuthorityId = t.UAUCReport.ResumptionAuthorityId,
                  }).ToListAsync();

            var lstUserIds = uaucQuery.Select(t => t.EndorserId).ToList();
            lstUserIds.AddRange(uaucQuery.Select(t => t.ResumptionAuthorityId));
            lstUserIds.AddRange(uaucQuery.Select(t => t.ReporterId));

            lstUserIds.AddRange(actionItemQuery.Select(t => t.ActionPartyId));
            lstUserIds.AddRange(actionItemQuery.Select(t => t.ActionVerifierId));
            //lstUserIds.AddRange(actionItemQuery.Select(t => t.ReassignmentApproverId));
            lstUserIds.AddRange(actionItemQuery.Select(t => t.ResumptionAuthorityId));
            lstUserIds.AddRange(actionItemQuery.Select(t => t.EndorserId));

            var lstUserNames = await _unitOfWork.UserRepository.GetQuery(t => lstUserIds.Contains(t.Id))
                .Select(t => new { t.Id, t.DisplayName }).ToListAsync();

            foreach (var uauc in uaucQuery)
            {
                switch (uauc.Status)
                {
                    case Status.UAUCReportWorkflowStatus.PendingEndorsement:
                        uauc.To = lstUserNames.Where(t => t.Id == uauc.EndorserId).Select(t => t.DisplayName)
                            .FirstOrDefault();
                        uauc.RequiredAction = "Require Endorsing/ Reverting/ Rejecting";
                        break;
                    case Status.UAUCReportWorkflowStatus.PendingForApproval:
                        uauc.To = lstUserNames.Where(t => t.Id == uauc.ResumptionAuthorityId).Select(t => t.DisplayName)
                            .FirstOrDefault();
                        uauc.RequiredAction = "Require Approving/ Reverting/ Rejecting";
                        break;
                    case Status.UAUCReportWorkflowStatus.Reverted:
                        uauc.To = lstUserNames.Where(t => t.Id == uauc.ReporterId).Select(t => t.DisplayName)
                            .FirstOrDefault();
                        uauc.RequiredAction = "	Require Submitting";
                        break;
                }
            }

            foreach (var actionItem in actionItemQuery)
            {
                actionItem.Ref = string.Format(Constant.UAUC.ReferenceNoFormat.ActionItemNo, actionItem.Ref,
                    actionItem.RunningNumber);
                switch (actionItem.Status)
                {

                    case Status.ActionItemWorkflowStatus.ActionSubmitted:
                        actionItem.To = lstUserNames.Where(t => t.Id == actionItem.ActionPartyId)
                            .Select(t => t.DisplayName)
                            .FirstOrDefault();
                        actionItem.RequiredAction = "Require Completing";
                        break;
                    case Status.ActionItemWorkflowStatus.PendingCancelledApproval:
                        actionItem.To = lstUserNames.Where(t => t.Id == actionItem.ActionPartyId)
                                        .Select(t => t.DisplayName)
                                        .FirstOrDefault();
                        actionItem.RequiredAction = "Require Approving/ Reverting/ Rejecting";
                        break;
                    case Status.ActionItemWorkflowStatus.PendingRevisedDueDateApproval:
                        {
                            if (actionItem.StopWork == true)
                            {
                                if (actionItem.LevelName == Constant.Level.LevelOne)
                                    actionItem.To = lstUserNames.Where(t => t.Id == actionItem.EndorserId)
                                               .Select(t => t.DisplayName)
                                               .FirstOrDefault();
                                else
                                    actionItem.To = lstUserNames.Where(t => t.Id == actionItem.ResumptionAuthorityId)
                                               .Select(t => t.DisplayName)
                                               .FirstOrDefault();
                            }
                            else
                            {
                                actionItem.To = lstUserNames.Where(t => t.Id == actionItem.EndorserId)
                                               .Select(t => t.DisplayName)
                                               .FirstOrDefault();
                            }
                            actionItem.RequiredAction = "Require Approval/ Reverting";
                            break;
                        }
                    case Status.ActionItemWorkflowStatus.PendingReassignActionPartyApproval:
                        {
                            if (actionItem.StopWork == true)
                            {
                                if (actionItem.LevelName == Constant.Level.LevelOne)
                                    actionItem.To = lstUserNames.Where(t => t.Id == actionItem.EndorserId)
                                               .Select(t => t.DisplayName)
                                               .FirstOrDefault();
                                else
                                    actionItem.To = lstUserNames.Where(t => t.Id == actionItem.ResumptionAuthorityId)
                                               .Select(t => t.DisplayName)
                                               .FirstOrDefault();
                            }
                            else
                            {
                                actionItem.To = lstUserNames.Where(t => t.Id == actionItem.EndorserId)
                                               .Select(t => t.DisplayName)
                                               .FirstOrDefault();
                            }
                            actionItem.RequiredAction = "Require Approval/ Reverting";
                            break;
                        }
                    case Status.ActionItemWorkflowStatus.ActionPendingVerification:
                        actionItem.To = lstUserNames.Where(t => t.Id == actionItem.ActionVerifierId)
                            .Select(t => t.DisplayName)
                            .FirstOrDefault();
                        actionItem.RequiredAction = "Require Approval/ Reverting";
                        break;
                }
            }

            var lstResults = uaucQuery.Concat(actionItemQuery);

            var lstResultIds = lstResults.Select(t => t.Id);

            var getUrlTask = await _unitOfWork.WorkflowTaskViewRepository
                                       .GetQuery(x => lstResultIds.Contains(x.RecordId) && (x.Status == "Open" || x.Status == "Pending"))
                                       .Select(x => new { x.RecordId, x.Url })
                                       .ToListAsync();

            lstResults = lstResults.Select(t =>
            {
                var url = getUrlTask.FirstOrDefault(x => x.RecordId == t.Id)?.Url;

                if (t.IsRecorsActionItem)
                {
                    return new MyTaskRemindItemViewModel
                    {
                        Id = t.Id,
                        Status = t.Status,
                        Ref = t.Ref,
                        SubmittedDate = t.SubmittedDate,
                        Title = t.Title,
                        ActionPartyId = t.ActionPartyId,
                        ActionVerifierId = t.ActionVerifierId,
                        RunningNumber = t.RunningNumber,
                        UpdatedAt = t.UpdatedAt,
                        IsRecorsActionItem = t.IsRecorsActionItem,
                        FindingId = t.FindingId,
                        DueDate = t.DueDate,
                        Url = url,
                        To = t.To,
                        RequiredAction = t.RequiredAction,
                        CountSendEmail = t.CountSendEmail,
                        SubmitDateSendEmail = t.SubmitDateSendEmail,
                        ResumptionAuthorityId = t.ResumptionAuthorityId,
                        EndorserId = t.EndorserId
                    };
                }
                else
                {
                    return new MyTaskRemindItemViewModel
                    {
                        Id = t.Id,
                        Status = t.Status,
                        Ref = t.Ref,
                        SubmittedDate = t.SubmittedDate,
                        Title = t.Title,
                        EndorserId = t.EndorserId,
                        ResumptionAuthorityId = t.ResumptionAuthorityId,
                        ReporterId = t.ReporterId,
                        UpdatedAt = t.UpdatedAt,
                        IsRecorsActionItem = t.IsRecorsActionItem,
                        Url = url,
                        To = t.To,
                        RequiredAction = t.RequiredAction,
                        CountSendEmail = t.CountSendEmail,
                        SubmitDateSendEmail = t.SubmitDateSendEmail,
                    };
                }
            });

            if (string.IsNullOrEmpty(request.OrderBy))
            {
                lstResults = lstResults.OrderByDescending(t => t.UpdatedAt);
            }
            else
            {
                lstResults = lstResults.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }

            var myTaskRemindItemViewModels = lstResults.ToList();
            var paged = myTaskRemindItemViewModels.Skip((request.PageNumber) * request.PageSize).Take(request.PageSize)
                .ToList();
            paged.ForEach(t => { t.SubmittedDate = t.SubmittedDate.ConvertToLocalTime(); });

            return new PaginatedResult<MyTaskRemindItemViewModel>(request.PageNumber, request.PageSize,
                myTaskRemindItemViewModels.Count(), paged);
        }

        public Task<bool> SendEmailReminderTaskInProgressAsync(SendEmailReminderTaskInProgressCommand request)
        {
            return commandProcessor.ProcessAsync<SendEmailReminderTaskInProgressCommand, bool>(request);
        }
    }
}
