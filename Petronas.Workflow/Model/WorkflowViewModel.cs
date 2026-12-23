using System.Collections.Generic;

namespace Petronas.Workflow.Model
{
    public class WorkflowViewModel
    {
        public WorkflowViewModel()
        {
            Commands = new List<WorkflowStateCommandCoreViewModel>();
            Controls = new List<WorkflowControlCoreViewModel>();
        }
        public string WorkflowName { get; set; }
        public string CurrentState { get; set; }
        public List<WorkflowStateCommandCoreViewModel> Commands { get; set; }
        public List<WorkflowControlCoreViewModel> Controls { get; set; }
        public int DefaultMode { get; set; }
    }
}
