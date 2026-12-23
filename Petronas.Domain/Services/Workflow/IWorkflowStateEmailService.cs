using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowStateEmail;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateEmail;
using Petronas.Model.Entities.Workflow;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Workflow
{
    public interface IWorkflowStateEmailService
    {
        Task<WorkflowStateEmailDetailViewModel> GetAsync(GetByIdCommand request);
        Task<PaginatedResult<WorkflowStateEmailViewModel>> SearchAsync(SearchWorkflowStateEmailCommand request);
        Task<WorkflowStateEmailViewModel> CreateAsync(CreateWorkflowStateEmailCommand request);
        Task<WorkflowStateEmailDetailViewModel> UpdateAsync(UpdateWorkflowStateEmailCommand request);
        Task<WorkflowStateEmailViewModel> DeleteAsync(DeleteByIdCommand request);
        Task<int> DeleteAsync(DeleteAllByIdCommand<WorkflowStateEmail> request);
    }
}
