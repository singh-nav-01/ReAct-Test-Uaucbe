using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowStateCommand;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateCommand;
using Petronas.Model.Entities.Workflow;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Workflow
{
    public interface IWorkflowStateCommandService
    {
        Task<WorkflowStateCommandViewModel> GetAsync(GetByIdCommand request);
        Task<PaginatedResult<WorkflowStateCommandViewModel>> SearchAsync(SearchWorkflowStateCommandCommand request);
        Task<WorkflowStateCommandViewModel> CreateAsync(CreateWorkflowStateCommandCommand request);
        Task<WorkflowStateCommandViewModel> UpdateAsync(UpdateWorkflowStateCommandCommand request);
        Task<WorkflowStateCommandViewModel> DeleteAsync(DeleteByIdCommand request);
        Task<int> DeleteAsync(DeleteAllByIdCommand<WorkflowStateCommand> request);
    }
}
