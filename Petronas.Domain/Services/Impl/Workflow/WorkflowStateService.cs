using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowState;
using Petronas.Domain.Services.Workflow;
using Petronas.Domain.ViewModel.Workflow.WorkflowState;
using Petronas.Model.Entities.Workflow;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.Workflow
{
    public class WorkflowStateService : BaseService, IWorkflowStateService
    {
        public WorkflowStateService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<WorkflowStateViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, WorkflowStateViewModel>(request);
        }

        public Task<PaginatedResult<WorkflowStateViewModel>> SearchAsync(SearchWorkflowStateCommand request)
        {
            return commandProcessor.ProcessAsync<SearchWorkflowStateCommand, PaginatedResult<WorkflowStateViewModel>>(request);
        }

        public Task<PaginatedResult<WorkflowStateViewModel>> SearchAllWorkflowState(SearchAllWorkflowStateCommand request)
        {
            return commandProcessor.ProcessAsync<SearchAllWorkflowStateCommand, PaginatedResult<WorkflowStateViewModel>>(request);
        }

        public Task<WorkflowStateViewModel> CreateAsync(CreateWorkflowStateCommand request)
        {
            return commandProcessor.ProcessAsync<CreateWorkflowStateCommand, WorkflowStateViewModel>(request);
        }

        public Task<WorkflowStateViewModel> UpdateAsync(UpdateWorkflowStateCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateWorkflowStateCommand, WorkflowStateViewModel>(request);
        }

        public Task<WorkflowStateViewModel> DeleteAsync(DeleteByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteByIdCommand, WorkflowStateViewModel>(request);
        }

        public Task<int> DeleteAsync(DeleteAllByIdCommand<WorkflowState> request)
        {
            return commandProcessor.ProcessAsync<DeleteAllByIdCommand<WorkflowState>, int>(request);
        }
    }
}
