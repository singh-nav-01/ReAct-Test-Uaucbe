using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowState;
using Petronas.Domain.ViewModel.Workflow.WorkflowState;
using Petronas.Model.Entities.Workflow;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Workflow
{
    public interface IWorkflowStateService
    {
        Task<WorkflowStateViewModel> GetAsync(GetByIdCommand request);
        Task<PaginatedResult<WorkflowStateViewModel>> SearchAsync(SearchWorkflowStateCommand request);
        Task<PaginatedResult<WorkflowStateViewModel>> SearchAllWorkflowState(SearchAllWorkflowStateCommand request);
        Task<WorkflowStateViewModel> CreateAsync(CreateWorkflowStateCommand request);
        Task<WorkflowStateViewModel> UpdateAsync(UpdateWorkflowStateCommand request);
        Task<WorkflowStateViewModel> DeleteAsync(DeleteByIdCommand request);
        Task<int> DeleteAsync(DeleteAllByIdCommand<WorkflowState> request);
    }
}
