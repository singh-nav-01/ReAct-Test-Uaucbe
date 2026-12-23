using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.FindingActionItem;
using Petronas.Domain.Services.UAUC;
using Petronas.Domain.ViewModel.FindingActionItem;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.UAUC
{
    public class FindingActionItemService : BaseService, IFindingActionItemService
    {
        #region Contructor
        public FindingActionItemService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }
        #endregion

        #region Finding
        public Task<PaginatedResult<FindingViewModel>> SearchAsync(FindingSearchCommand request)
        {
            return commandProcessor.ProcessAsync<FindingSearchCommand, PaginatedResult<FindingViewModel>>(request);
        }

        public Task<Guid> CreateAsync(FindingCreateCommand request)
        {
            return commandProcessor.ProcessAsync<FindingCreateCommand, Guid>(request);
        }

        public Task<Guid> UpdateAsync(FindingUpdateCommand request)
        {
            return commandProcessor.ProcessAsync<FindingUpdateCommand, Guid>(request);
        }

        public Task<bool> DeleteAsync(FindingDeleteByIdCommand request)
        {
            return commandProcessor.ProcessAsync<FindingDeleteByIdCommand, bool>(request);
        }

        public Task<FindingViewModel> GetFindingById(GetByIdCommand getByIdCommand)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, FindingViewModel>(getByIdCommand);
        }

        public Task<bool> CheckHasFinding(CheckHasFindingCommand command)
        {
            return commandProcessor.ProcessAsync<CheckHasFindingCommand, bool>(command);
        }

        public Task<bool> CheckHasActionItem(CheckHasActionItemCommand command)
        {
            return commandProcessor.ProcessAsync<CheckHasActionItemCommand, bool>(command);
        }

        public Task<bool> SubmitAllFinding(SubmitAllFindingCommand command)
        {
            return commandProcessor.ProcessAsync<SubmitAllFindingCommand, bool>(command);
        }
        #endregion

        #region ActionItem
        public Task<PaginatedResult<ActionItemViewModel>> SearchActionItemFilter(ActionItemSearchCommand command)
        {
            return commandProcessor.ProcessAsync<ActionItemSearchCommand, PaginatedResult<ActionItemViewModel>>(command);
        }

        public Task<ActionItemViewModel> GetActionItemById(GetByIdCommand body)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, ActionItemViewModel>(body);
        }

        public Task<ActionItemViewModel> GetActionItemByFindingIdAsync(ActionItemSearchCommand command)
        {
            return commandProcessor.ProcessAsync<ActionItemSearchCommand, ActionItemViewModel>(command);
        }

        public Task<int> CountActionItem(ActionItemCountCommand command)
        {
            return commandProcessor.ProcessAsync<ActionItemCountCommand, int>(command);
        }

        public Task<Guid> CreateActionItemAsync(CreateActionItemCommand command)
        {
            return commandProcessor.ProcessAsync<CreateActionItemCommand, Guid>(command);
        }

        public Task<bool> UpdateActionItemAsync(ActionItemUpdateCommand command)
        {
            return commandProcessor.ProcessAsync<ActionItemUpdateCommand, bool>(command);
        }

        public Task<FindingViewModel> GetAsync(FindingSearchCommand command)
        {
            return commandProcessor.ProcessAsync<FindingSearchCommand, FindingViewModel>(command);
        }

        public Task<bool> RevisedDueDateAsync(RevisedDueDateCommand command)
        {
            return commandProcessor.ProcessAsync<RevisedDueDateCommand, bool>(command);
        }

        public Task<bool> RevertRevisedDueDateAsync(RevertRevisedDueDateCommand command)
        {
            return commandProcessor.ProcessAsync<RevertRevisedDueDateCommand, bool>(command);
        }

        public Task<bool> ReassignActionPartyAsync(ReassignActionPartyCommand command)
        {
            return commandProcessor.ProcessAsync<ReassignActionPartyCommand, bool>(command);
        }

        public Task<bool> RevertReassignActionPartyAsync(RevertReassignActionPartyCommand command)
        {
            return commandProcessor.ProcessAsync<RevertReassignActionPartyCommand, bool>(command);
        }

        public Task<bool> RevertVerifyAsync(RevertVerifyCommand command)
        {
            return commandProcessor.ProcessAsync<RevertVerifyCommand, bool>(command);
        }

        public Task<bool> RevertActionItemCancellationAsync(RevertActionItemCancellationCommand command)
        {
            return commandProcessor.ProcessAsync<RevertActionItemCancellationCommand, bool>(command);
        }

        public Task<bool> DeleteActionItemById(DeleteByIdCommand command)
        {
            return commandProcessor.ProcessAsync<DeleteByIdCommand, bool>(command);
        }

        public Task<bool> ApproveReassignActionPartyAsync(ApproveReassignActionPartyCommand command)
        {
            return commandProcessor.ProcessAsync<ApproveReassignActionPartyCommand, bool>(command);
        }

        public Task<bool> ApproveRevisedDueDateAsync(ApproveRevisedDueDateCommand command)
        {
            return commandProcessor.ProcessAsync<ApproveRevisedDueDateCommand, bool>(command);
        }

        public Task<bool> CancelActionItemAsync(CancelActionItemCommand command)
        {
            return commandProcessor.ProcessAsync<CancelActionItemCommand, bool>(command);
        }
        #endregion
    }
}
