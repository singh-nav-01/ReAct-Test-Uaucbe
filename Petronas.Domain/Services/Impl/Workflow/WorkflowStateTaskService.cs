using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowStateTask;
using Petronas.Domain.Services.Workflow;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateTask;
using Petronas.Model.Entities.Workflow;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.Workflow
{
    public class WorkflowStateTaskService : BaseService, IWorkflowStateTaskService
    {
        public WorkflowStateTaskService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<WorkflowStateTaskDetailViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, WorkflowStateTaskDetailViewModel>(request);
        }

        public Task<PaginatedResult<WorkflowStateTaskViewModel>> SearchAsync(SearchWorkflowStateTaskCommand request)
        {
            return commandProcessor.ProcessAsync<SearchWorkflowStateTaskCommand, PaginatedResult<WorkflowStateTaskViewModel>>(request);
        }

        public Task<WorkflowStateTaskViewModel> CreateAsync(CreateWorkflowStateTaskCommand request)
        {
            return commandProcessor.ProcessAsync<CreateWorkflowStateTaskCommand, WorkflowStateTaskViewModel>(request);
        }

        public Task<WorkflowStateTaskDetailViewModel> UpdateAsync(UpdateWorkflowStateTaskCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateWorkflowStateTaskCommand, WorkflowStateTaskDetailViewModel>(request);
        }

        public Task<WorkflowStateTaskViewModel> DeleteAsync(DeleteByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteByIdCommand, WorkflowStateTaskViewModel>(request);
        }

        public Task<int> DeleteAsync(DeleteAllByIdCommand<WorkflowStateTask> request)
        {
            return commandProcessor.ProcessAsync<DeleteAllByIdCommand<WorkflowStateTask>, int>(request);
        }
    }
}
