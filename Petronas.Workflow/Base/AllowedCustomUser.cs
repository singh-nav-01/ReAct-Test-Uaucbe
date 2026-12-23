using System;

namespace Petronas.Workflow.Base
{
    public class AllowedCustomUser
    {
        public string UserName { get; set; }
        public Guid UserId { get; set; }
        public string UserRole { get; set; }
        public Guid UserRoleId { get; set; }
    }
}
