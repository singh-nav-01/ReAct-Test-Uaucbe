using System;

namespace Petronas.Data.ResponseModel
{
    public class AuthenticationResponse
    {
        public bool IsValid { get; set; }

        public bool IsUserExist { get; set; }

        public string UserName { get; set; }

        public string Email { get; set; }

        public string DisplayName { get; set; }

        public string RoleNames { get; set; }

        public string RoleIds { get; set; }

        public Guid UserId { get; set; }
    }

}
