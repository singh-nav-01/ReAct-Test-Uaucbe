using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowStateTask;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateTask;
using Petronas.Model.Entities.Workflow;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Workflow
{
    public interface IWorkflowStateTaskService
    {
        Task<WorkflowStateTaskDetailViewModel> GetAsync(GetByIdCommand request);
        Task<PaginatedResult<WorkflowStateTaskViewModel>> SearchAsync(SearchWorkflowStateTaskCommand request);
        Task<WorkflowStateTaskViewModel> CreateAsync(CreateWorkflowStateTaskCommand request);
        Task<WorkflowStateTaskDetailViewModel> UpdateAsync(UpdateWorkflowStateTaskCommand request);
        Task<WorkflowStateTaskViewModel> DeleteAsync(DeleteByIdCommand request);
        Task<int> DeleteAsync(DeleteAllByIdCommand<WorkflowStateTask> request);
    }
}
