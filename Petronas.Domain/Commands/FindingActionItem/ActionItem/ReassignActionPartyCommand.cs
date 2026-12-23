using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.FindingActionItem
{
    public class ReassignActionPartyCommand : ICommand
    {
        public Guid RecordId { get; set; }
        public string Remark { get; set; }
        public Guid CommandId { get; set; }

        public Guid NewActionPartyId { get; set; }

        public string UserName { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
