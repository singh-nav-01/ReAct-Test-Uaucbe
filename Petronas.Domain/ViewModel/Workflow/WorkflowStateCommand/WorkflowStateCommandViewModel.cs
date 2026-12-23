using Petronas.Core.Common;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowStateCommand
{
    public class WorkflowStateCommandViewModel
    {
        public Guid Id { get; set; }
        public string InternalName { get; set; }
        public string DisplayName { get; set; }
        public string Description { get; set; }
        public string NextStateName { get; set; }
        public string VisibilityCustomScriptFunction { get; set; }
        public int Order { get; set; }
        public Guid? NextStateId { get; set; }
        public string ActionCustomScriptFunction { get; set; }
        public WorkflowTaskAction WorkflowTaskAction { get; set; }
        public string CustomImplementation { get; set; }
        public Guid WorkflowStateId { get; set; }
        public bool IsAllowPermissionChecking { get; set; }
        public IEnumerable<Guid> WorkflowActorIds { get; set; }
    }
}
