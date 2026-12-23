using Autofac;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowExecution;
using Petronas.Workflow.Base;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowExecution
{
    public class WorkflowExecutionHandler : BaseHandler, ICommandHandler<WorkflowExecutionCommand, bool>
    {
        private readonly IComponentContext _componentContext;
        public WorkflowExecutionHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext) : base(unitOfWork)
        {
            _componentContext = componentContext;
        }

        public async Task<bool> ExecuteAsync(WorkflowExecutionCommand request)
        {

            var wfBase = new WorkflowConfigurationBase(_componentContext);
            await wfBase.Execute(request);
            await unitOfWork.SaveChangesAsync();

            return false;
        }
    }
}
