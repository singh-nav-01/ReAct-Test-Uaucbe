using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowActor;
using Petronas.Domain.ViewModel.Workflow.WorkflowActor;
using Petronas.Model.Entities.Workflow;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Workflow
{
    public interface IWorkflowActorService
    {
        Task<WorkflowActorViewModel> GetAsync(GetByIdCommand request);
        Task<PaginatedResult<WorkflowActorViewModel>> SearchAsync(SearchWorkflowActorCommand request);
        Task<WorkflowActorViewModel> CreateAsync(CreateWorkflowActorCommand request);
        Task<WorkflowActorViewModel> UpdateAsync(UpdateWorkflowActorCommand request);
        Task<WorkflowActorViewModel> DeleteAsync(DeleteByIdCommand request);
        Task<int> DeleteAsync(DeleteAllByIdCommand<WorkflowActor> request);
    }
}
