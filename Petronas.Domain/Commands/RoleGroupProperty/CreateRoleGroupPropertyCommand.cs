using Petronas.Core.Command;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.RoleGroupProperty
{
    public class CreateRoleGroupPropertyCommand : ICommand
    {
        public Guid Id { get; set; }
        public Guid? MdEnterpriseId { get; set; }
        public Guid RoleId { get; set; }
        public List<Guid> MdLocationId { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
    }
}
