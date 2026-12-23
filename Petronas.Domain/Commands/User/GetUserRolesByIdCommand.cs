using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.User
{
    public class GetUserRolesByIdCommand : ICommand
    {
        public Guid Id { get; set; }
    }
}
