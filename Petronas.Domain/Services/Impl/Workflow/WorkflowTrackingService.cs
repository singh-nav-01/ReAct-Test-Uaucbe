using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowTracking;
using Petronas.Domain.Services.Workflow;
using Petronas.Workflow.Model;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.Workflow
{
    public class WorkflowTrackingService : BaseService, IWorkflowTrackingService
    {
        public WorkflowTrackingService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<PaginatedResult<WorkflowTrackingViewModel>> GetAsync(GetWorkflowTrackingsCommand request)
        {
            return commandProcessor.ProcessAsync<GetWorkflowTrackingsCommand, PaginatedResult<WorkflowTrackingViewModel>>(request);
        }
        public Task<PaginatedResult<WorkflowTrackingViewModel>> GetMultipleAsync(GetMultipleWorkflowTrackingsCommand request)
        {
            return commandProcessor.ProcessAsync<GetMultipleWorkflowTrackingsCommand, PaginatedResult<WorkflowTrackingViewModel>>(request);
        }
    }
}
