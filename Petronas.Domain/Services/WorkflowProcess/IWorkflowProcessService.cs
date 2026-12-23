using Petronas.Domain.Commands.WorkflowProcess;
using Petronas.Domain.ViewModel.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.WorkflowProcess
{
    public interface IWorkflowProcessService
    {
        Task<List<ProcessFlowItemViewModel>> GetAimWorkflowProcess(GetAimWorkflowProcessCommand request);
    }
}
