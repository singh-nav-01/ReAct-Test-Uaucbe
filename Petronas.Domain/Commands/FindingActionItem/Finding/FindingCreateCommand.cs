using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.FindingActionItem
{
    public class FindingCreateCommand : ICommand
    {
        public Guid Id { get; set; }

        public Guid FindingCategoryId { get; set; }

        public string FindingNumber { get; set; }

        public bool IsSubmit { get; set; }

        public string FindingDetails { get; set; }

        public Guid UAUCReportId { get; set; }

        public Guid WorkflowInstanceId { get; set; }

        public Guid WorkflowInstanceParentId { get; set; }

        public string WorkflowConfiguration { get; set; }

        public Guid CommandId { get; set; }
        public string CommandName { get; set; }
        public string Status { get; set; }

    }
}
