using Petronas.Core.Command;
using Petronas.Domain.Commands.Workflow.WorkflowExecution;
using Petronas.Domain.Services.Workflow;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.Workflow
{
    public class WorkflowExecutionService : BaseService, IWorfklowExecutionService
    {
        public WorkflowExecutionService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<bool> ExecuteAsync(WorkflowExecutionCommand request)
        {
            return commandProcessor.ProcessAsync<WorkflowExecutionCommand, bool>(request);
        }

    }
}
