using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowStateControl;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateControl;
using Petronas.Model.Entities.Workflow;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Workflow
{
    public interface IWorkflowStateControlService
    {
        Task<WorkflowStateControlDetailViewModel> GetAsync(GetByIdCommand request);
        Task<PaginatedResult<WorkflowStateControlViewModel>> SearchAsync(SearchWorkflowStateControlCommand request);
        Task<WorkflowStateControlViewModel> CreateAsync(CreateWorkflowStateControlCommand request);
        Task<bool> CreateMultipleAsync(CreateMultipleWorkflowStateControlCommand request);
        Task<WorkflowStateControlDetailViewModel> UpdateAsync(UpdateWorkflowStateControlCommand request);
        Task<WorkflowStateControlViewModel> DeleteAsync(DeleteByIdCommand request);
        Task<int> DeleteAsync(DeleteAllByIdCommand<WorkflowStateControl> request);
    }
}
