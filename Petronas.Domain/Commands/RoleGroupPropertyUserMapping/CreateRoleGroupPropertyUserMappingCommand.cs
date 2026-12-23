using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.RoleGroupPropertyUserMapping
{
    public class CreateRoleGroupPropertyUserMappingCommand : ICommand
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid? RoleGroupPropertyId { get; set; }
        public Guid? MdEnterpriseId { get; set; }
        public Guid RoleId { get; set; }
        public Guid? MdLocationId { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }

        public string UserName { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
