using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.User
{
    public class CheckCurrentUserHasRoleAndOpuIdCommand : ICommand
    {
        public Guid OpuId { get; set; }
        public string RoleName { get; set; }
    }
}
