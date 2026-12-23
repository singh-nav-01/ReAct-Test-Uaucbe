using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowParameter;
using Petronas.Domain.Services.Workflow;
using Petronas.Domain.ViewModel.Workflow.WorkflowParameter;
using Petronas.Model.Entities.Workflow;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.Workflow
{
    public class WorkflowParameterService : BaseService, IWorkflowParameterService
    {
        public WorkflowParameterService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<WorkflowParameterViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, WorkflowParameterViewModel>(request);
        }

        public Task<PaginatedResult<WorkflowParameterViewModel>> SearchAsync(SearchWorkflowParameterCommand request)
        {
            return commandProcessor.ProcessAsync<SearchWorkflowParameterCommand, PaginatedResult<WorkflowParameterViewModel>>(request);
        }

        public Task<WorkflowParameterViewModel> CreateAsync(CreateWorkflowParameterCommand request)
        {
            return commandProcessor.ProcessAsync<CreateWorkflowParameterCommand, WorkflowParameterViewModel>(request);
        }

        public Task<WorkflowParameterViewModel> UpdateAsync(UpdateWorkflowParameterCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateWorkflowParameterCommand, WorkflowParameterViewModel>(request);
        }

        public Task<WorkflowParameterViewModel> DeleteAsync(DeleteByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteByIdCommand, WorkflowParameterViewModel>(request);
        }

        public Task<int> DeleteAsync(DeleteAllByIdCommand<WorkflowParameter> request)
        {
            return commandProcessor.ProcessAsync<DeleteAllByIdCommand<WorkflowParameter>, int>(request);
        }
    }
}
