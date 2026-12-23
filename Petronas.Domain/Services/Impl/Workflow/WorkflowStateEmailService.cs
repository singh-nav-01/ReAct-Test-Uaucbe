using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowStateEmail;
using Petronas.Domain.Services.Workflow;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateEmail;
using Petronas.Model.Entities.Workflow;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.Workflow
{
    public class WorkflowStateEmailService : BaseService, IWorkflowStateEmailService
    {
        public WorkflowStateEmailService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<WorkflowStateEmailDetailViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, WorkflowStateEmailDetailViewModel>(request);
        }

        public Task<PaginatedResult<WorkflowStateEmailViewModel>> SearchAsync(SearchWorkflowStateEmailCommand request)
        {
            return commandProcessor.ProcessAsync<SearchWorkflowStateEmailCommand, PaginatedResult<WorkflowStateEmailViewModel>>(request);
        }

        public Task<WorkflowStateEmailViewModel> CreateAsync(CreateWorkflowStateEmailCommand request)
        {
            return commandProcessor.ProcessAsync<CreateWorkflowStateEmailCommand, WorkflowStateEmailViewModel>(request);
        }

        public Task<WorkflowStateEmailDetailViewModel> UpdateAsync(UpdateWorkflowStateEmailCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateWorkflowStateEmailCommand, WorkflowStateEmailDetailViewModel>(request);
        }

        public Task<WorkflowStateEmailViewModel> DeleteAsync(DeleteByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteByIdCommand, WorkflowStateEmailViewModel>(request);
        }

        public Task<int> DeleteAsync(DeleteAllByIdCommand<WorkflowStateEmail> request)
        {
            return commandProcessor.ProcessAsync<DeleteAllByIdCommand<WorkflowStateEmail>, int>(request);
        }
    }
}
