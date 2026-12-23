using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowActor;
using Petronas.Domain.Services.Workflow;
using Petronas.Domain.ViewModel.Workflow.WorkflowActor;
using Petronas.Model.Entities.Workflow;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.Workflow
{
    public class WorkflowActorService : BaseService, IWorkflowActorService
    {
        public WorkflowActorService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<WorkflowActorViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, WorkflowActorViewModel>(request);
        }

        public Task<PaginatedResult<WorkflowActorViewModel>> SearchAsync(SearchWorkflowActorCommand request)
        {
            return commandProcessor.ProcessAsync<SearchWorkflowActorCommand, PaginatedResult<WorkflowActorViewModel>>(request);
        }

        public Task<WorkflowActorViewModel> CreateAsync(CreateWorkflowActorCommand request)
        {
            return commandProcessor.ProcessAsync<CreateWorkflowActorCommand, WorkflowActorViewModel>(request);
        }

        public Task<WorkflowActorViewModel> UpdateAsync(UpdateWorkflowActorCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateWorkflowActorCommand, WorkflowActorViewModel>(request);
        }

        public Task<WorkflowActorViewModel> DeleteAsync(DeleteByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteByIdCommand, WorkflowActorViewModel>(request);
        }

        public Task<int> DeleteAsync(DeleteAllByIdCommand<WorkflowActor> request)
        {
            return commandProcessor.ProcessAsync<DeleteAllByIdCommand<WorkflowActor>, int>(request);
        }
    }
}
