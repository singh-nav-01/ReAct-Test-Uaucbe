using Petronas.Core.Common;
using System;

namespace Petronas.Workflow.Model
{
    public class WorkflowControlCoreViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public WorkflowControlType Type { get; set; }
        public WorkflowControlAccessMode AccessMode { get; set; }
        public int Order { get; set; }
    }
}
