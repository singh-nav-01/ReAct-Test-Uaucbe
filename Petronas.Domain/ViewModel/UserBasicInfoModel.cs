using Petronas.Model.Entities.Identity;
using System;

namespace Petronas.Domain.ViewModel
{
    public class UserBasicInfoModel
    {
        public UserBasicInfoModel()
        {
        }

        public UserBasicInfoModel(ApplicationUser u)
        {
            Id = u.Id;
            Username = u.UserName;
            Name = u.DisplayName;
            Email = u.Email;
        }

        public Guid Id { get; set; }
        public string Username { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }
}
