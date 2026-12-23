using System;

namespace Petronas.Domain.ViewModel.Role
{
    public class CreateUpdateRoleModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}
