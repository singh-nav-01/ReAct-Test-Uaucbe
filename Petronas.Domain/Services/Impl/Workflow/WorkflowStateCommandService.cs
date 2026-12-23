using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowStateCommand;
using Petronas.Domain.Services.Workflow;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateCommand;
using Petronas.Model.Entities.Workflow;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.Workflow
{
    public class WorkflowStateCommandService : BaseService, IWorkflowStateCommandService
    {
        public WorkflowStateCommandService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<WorkflowStateCommandViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, WorkflowStateCommandViewModel>(request);
        }

        public Task<PaginatedResult<WorkflowStateCommandViewModel>> SearchAsync(SearchWorkflowStateCommandCommand request)
        {
            return commandProcessor.ProcessAsync<SearchWorkflowStateCommandCommand, PaginatedResult<WorkflowStateCommandViewModel>>(request);
        }

        public Task<WorkflowStateCommandViewModel> CreateAsync(CreateWorkflowStateCommandCommand request)
        {
            return commandProcessor.ProcessAsync<CreateWorkflowStateCommandCommand, WorkflowStateCommandViewModel>(request);
        }

        public Task<WorkflowStateCommandViewModel> UpdateAsync(UpdateWorkflowStateCommandCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateWorkflowStateCommandCommand, WorkflowStateCommandViewModel>(request);
        }

        public Task<WorkflowStateCommandViewModel> DeleteAsync(DeleteByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteByIdCommand, WorkflowStateCommandViewModel>(request);
        }

        public Task<int> DeleteAsync(DeleteAllByIdCommand<WorkflowStateCommand> request)
        {
            return commandProcessor.ProcessAsync<DeleteAllByIdCommand<WorkflowStateCommand>, int>(request);
        }
    }
}
