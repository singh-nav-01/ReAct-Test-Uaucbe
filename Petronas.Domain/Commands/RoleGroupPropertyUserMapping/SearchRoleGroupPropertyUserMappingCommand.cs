using System;

namespace Petronas.Domain.Commands.RoleGroupPropertyUserMapping
{
    public class SearchRoleGroupPropertyUserMappingCommand : SearchCommand
    {
        public Guid? MdLocationId { get; set; }
        public Guid? RoleId { get; set; }
        public Guid? RoleGroupPropertyId { get; set; }
    }

}