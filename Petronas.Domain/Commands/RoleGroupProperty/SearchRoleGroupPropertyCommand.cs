using System;

namespace Petronas.Domain.Commands.RoleGroupProperty
{
    public class SearchRoleGroupPropertyCommand : SearchCommand
    {
        public Guid? MdLocationId { get; set; }
        public Guid? RoleId { get; set; }
    }
}