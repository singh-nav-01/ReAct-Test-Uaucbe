using System;

namespace Petronas.Domain.Commands.User
{
    public class GetUserDepartmentOpuCommand
    {
        public Guid EnterpriseId { get; set; }

        public Guid? UserId { get; set; }
            
        public string UserName { get; set; }

        public string Email { get; set; }
    }
}
