using Microsoft.AspNet.Identity;
using Petronas.Data.Infrastructure;
using Petronas.Model.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Data.Common
{
    public interface IUserRepository : IMdRepository<ApplicationUser>, IDisposable
    {
        Task<IdentityResult> CreateUserWithListRoleNames(ApplicationUser request, string password, List<string> listRoleNames);
        Task<ApplicationUser> FindUser(string userName, string password);
        IList<string> GetUserRole(Guid userId);
        Task<IdentityResult> CreateAsync(ApplicationUser user);
        Task<IdentityResult> CreateAsync(ApplicationUser user, string password, bool isLogIntegration = true);
        Task<IdentityResult> UpdateAsync(ApplicationUser user);
        Task<IdentityResult> AddLoginAsync(Guid userId, UserLoginInfo login);
        Task<IdentityResult> RemoveRolesFromUser(Guid userId, string[] roleNames);
        Task<IdentityResult> AddRolesToUser(Guid userId, string[] roleNames);
        void AddWithoutLog(ApplicationUser entity);
        void UpdateWithoutLog(ApplicationUser entity);
        void AddWithPassword(ApplicationUser entity);
        Task<IdentityResult> ResetPasswordAsync(string email, string newPassword);
        Task<IdentityResult> RemoveRolesFromUser(Guid userId, List<string> roleNames);

    }
}