using Petronas.Domain.Commands.Workflow.WorkflowExecution;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Workflow
{
    public interface IWorfklowExecutionService
    {
        Task<bool> ExecuteAsync(WorkflowExecutionCommand request);
    }
}
