using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowConfiguration;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowConfiguration
{
    public class CheckCanDeleteWorkflowConfiguration : BaseHandler, ICommandHandler<CheckCanDeleteWorkflowConfigurationCommand, bool>
    {
        public CheckCanDeleteWorkflowConfiguration(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(CheckCanDeleteWorkflowConfigurationCommand request)
        {
            var workflowConfiguration = unitOfWork.WorkflowConfigurationRepository.GetQuery()
                .Where(i => i.Id == request.Id);
            var workflowState = unitOfWork.WorkflowStateRepository.GetQuery();
            var workflowInstance = unitOfWork.WorkflowInstanceRepository.GetQuery();

            var joinStatement = await (from wc in workflowConfiguration
                                       join ws in workflowState on wc.Id equals ws.WorkflowConfigurationId
                                       join wi in workflowInstance on ws.Id equals wi.WorkflowStateId
                                       select ws).ToListAsync();

            if (joinStatement.Any())
            {
                return false;
            }
            return true;
        }
    }
}
