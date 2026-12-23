using System;

namespace Petronas.Domain.ViewModel.IGA
{
    public class IgaGetUserRolesDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid EnterpriseId { get; set; }
        public string EnterpriseName { get; set; }
        public Guid? LocationId { get; set; }
        public string LocationName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public Guid RoleId { get; set; }
        public string RoleName { get; set; }
        public string RoleIdEnterpriseId => !LocationId.HasValue ? $"{RoleId}--{EnterpriseId}" : string.Empty;
        public string RoleIdLocationId => LocationId.HasValue ? $"{RoleId}--{LocationId}" : string.Empty;
    }

}
