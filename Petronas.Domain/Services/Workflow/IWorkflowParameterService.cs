using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowParameter;
using Petronas.Domain.ViewModel.Workflow.WorkflowParameter;
using Petronas.Model.Entities.Workflow;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Workflow
{
    public interface IWorkflowParameterService
    {
        Task<WorkflowParameterViewModel> GetAsync(GetByIdCommand request);
        Task<PaginatedResult<WorkflowParameterViewModel>> SearchAsync(SearchWorkflowParameterCommand request);
        Task<WorkflowParameterViewModel> CreateAsync(CreateWorkflowParameterCommand request);
        Task<WorkflowParameterViewModel> UpdateAsync(UpdateWorkflowParameterCommand request);
        Task<WorkflowParameterViewModel> DeleteAsync(DeleteByIdCommand request);
        Task<int> DeleteAsync(DeleteAllByIdCommand<WorkflowParameter> request);
    }
}
