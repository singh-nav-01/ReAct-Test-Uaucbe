using Petronas.Core.Command;
using Petronas.Domain.Commands.WorkflowProcess;
using Petronas.Domain.Services.WorkflowProcess;
using Petronas.Domain.ViewModel.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.WorkflowProcess
{
    public class WorkflowProcessService : BaseService, IWorkflowProcessService
    {
        public WorkflowProcessService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<List<ProcessFlowItemViewModel>> GetAimWorkflowProcess(GetAimWorkflowProcessCommand request)
        {
            return commandProcessor.ProcessAsync<GetAimWorkflowProcessCommand, List<ProcessFlowItemViewModel>>(request);
        }
    }
}
