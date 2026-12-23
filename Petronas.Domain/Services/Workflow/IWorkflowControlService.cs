using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.Workflow.WorkflowControl;
using Petronas.Domain.ViewModel.Workflow.WorkflowControl;
using Petronas.Model.Entities.Workflow;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Workflow
{
    public interface IWorkflowControlService
    {
        Task<WorkflowControlDetailViewModel> GetAsync(GetByIdCommand request);
        Task<PaginatedResult<WorkflowControlViewModel>> SearchAsync(SearchWorkflowControlCommand request);
        Task<List<WorkflowControlViewModel>> SearchByStateId(SearchWorkflowControlByStateIdCommand request);
        Task<WorkflowControlViewModel> CreateAsync(CreateWorkflowControlCommand request);
        Task<WorkflowControlDetailViewModel> UpdateAsync(UpdateWorkflowControlCommand request);
        Task<WorkflowControlViewModel> DeleteAsync(DeleteByIdCommand request);
        Task<int> DeleteAsync(DeleteAllByIdCommand<WorkflowControl> request);
    }
}
