using Petronas.Core.Command;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.Role
{
    public class AssignRolesToUserCommand : ICommand
    {
        public AssignRolesToUserCommand(Guid userId, List<Guid> roles)
        {
            this.Roles = roles;
            this.UserId = userId;
        }
        /// <summary>
        /// List of roles
        /// </summary>
        public List<Guid> Roles { get; set; }

        /// <summary>
        /// User Id
        /// </summary>
        public Guid UserId { get; set; }
    }
}
