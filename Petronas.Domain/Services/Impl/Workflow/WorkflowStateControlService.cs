using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowStateControl;
using Petronas.Domain.Services.Workflow;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateControl;
using Petronas.Model.Entities.Workflow;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.Workflow
{
    public class WorkflowStateControlService : BaseService, IWorkflowStateControlService
    {
        public WorkflowStateControlService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<WorkflowStateControlDetailViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, WorkflowStateControlDetailViewModel>(request);
        }

        public Task<PaginatedResult<WorkflowStateControlViewModel>> SearchAsync(SearchWorkflowStateControlCommand request)
        {
            return commandProcessor.ProcessAsync<SearchWorkflowStateControlCommand, PaginatedResult<WorkflowStateControlViewModel>>(request);
        }

        public Task<WorkflowStateControlViewModel> CreateAsync(CreateWorkflowStateControlCommand request)
        {
            return commandProcessor.ProcessAsync<CreateWorkflowStateControlCommand, WorkflowStateControlViewModel>(request);
        }

        public Task<bool> CreateMultipleAsync(CreateMultipleWorkflowStateControlCommand request)
        {
            return commandProcessor.ProcessAsync<CreateMultipleWorkflowStateControlCommand, bool>(request);
        }

        public Task<WorkflowStateControlDetailViewModel> UpdateAsync(UpdateWorkflowStateControlCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateWorkflowStateControlCommand, WorkflowStateControlDetailViewModel>(request);
        }

        public Task<WorkflowStateControlViewModel> DeleteAsync(DeleteByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteByIdCommand, WorkflowStateControlViewModel>(request);
        }

        public Task<int> DeleteAsync(DeleteAllByIdCommand<WorkflowStateControl> request)
        {
            return commandProcessor.ProcessAsync<DeleteAllByIdCommand<WorkflowStateControl>, int>(request);
        }
    }
}
