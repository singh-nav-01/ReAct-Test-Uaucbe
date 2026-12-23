using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowStateEmail
{
    public class CreateWorkflowStateEmailViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Subject { get; set; }

        public string Body { get; set; }

        public string CustomImplementation { get; set; }

        public Guid? EmailTemplateId { get; set; }

        public Guid WorkflowStateId { get; set; }

        public List<Guid> WorkflowActorIds { get; set; }

        public List<Guid> WorkflowActorCcIds { get; set; }
    }
}
