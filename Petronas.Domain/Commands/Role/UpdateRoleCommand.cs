using Petronas.Core.Command;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.Role
{
    public class UpdateRoleCommand : ICommand
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<Guid> AccessRightIds { get; set; }
        public bool? IsActive { get; set; }
    }
}
