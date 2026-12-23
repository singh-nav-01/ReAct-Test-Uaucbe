using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowTracking;
using Petronas.Workflow.Model;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Workflow
{
    public interface IWorkflowTrackingService
    {
        Task<PaginatedResult<WorkflowTrackingViewModel>> GetAsync(GetWorkflowTrackingsCommand request);
        Task<PaginatedResult<WorkflowTrackingViewModel>> GetMultipleAsync(GetMultipleWorkflowTrackingsCommand request);
    }
}
