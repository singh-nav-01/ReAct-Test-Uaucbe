using System;
using System.Collections.Generic;

namespace Petronas.Domain.Models
{
    [Serializable]
    public class WorkflowInstanceItem
    {
        public Guid Id { get; set; }

        public Guid WorkflowConfigurationId { get; set; }

        public Guid WorkflowStateId { get; set; }

        public Guid RecordId { get; set; }

        public Dictionary<string, string> StateData { get; set; }

        public bool WorkflowEnd { get; set; }

        public string WorkflowOwner { get; set; }

        public string WorkflowStateName { get; set; }

        public Guid WorkflowInstanceParentId { get; set; }

        public string Remark { get; set; }
    }
}
