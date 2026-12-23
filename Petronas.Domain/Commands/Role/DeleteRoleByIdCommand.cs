using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.Role
{
    public class DeleteRoleByIdCommand : ICommand
    {
        public Guid Id { get; set; }
    }
}
