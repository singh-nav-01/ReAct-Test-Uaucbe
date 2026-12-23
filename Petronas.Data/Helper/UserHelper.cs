using Microsoft.Owin.Security;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Model.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Data.Helper
{
    public static class UserHelper
    {
        public static List<string> GetRolesOfCurrentUser(IApplicationSignInManager signInManager, IPetronasUnitOfWork unitOfWork)
        {
            if (signInManager.CurrentUserId == Guid.Empty) return new List<string>();

            var query = GetUserRoleQuery(unitOfWork, signInManager.CurrentUserId);
            var rolesOfUser = query.ToList();

            return rolesOfUser;
        }

        public static async Task<List<string>> GetRolesOfCurrentUserAsync(IApplicationSignInManager signInManager, IPetronasUnitOfWork unitOfWork)
        {
            if (signInManager.CurrentUserId == Guid.Empty) return new List<string>();

            var query = GetUserRoleQuery(unitOfWork, signInManager.CurrentUserId);
            var rolesOfUser = await query.ToListAsync();

            return rolesOfUser;
        }

        private static IQueryable<string> GetUserRoleQuery(IPetronasUnitOfWork unitOfWork, Guid currentUserId)
        {
            var query = unitOfWork.UserRepository.GetQuery()
                .Where(m => m.Id == currentUserId)
                .SelectMany(m => m.Roles
                    .Select(n => n.Role.Name));
            return query;
        }

        public static async Task<UserInformationViewModel> GetUserInformation(IApplicationSignInManager signInManager, IPetronasUnitOfWork unitOfWork)
        {
            if (signInManager.CurrentUserId == Guid.Empty) return new UserInformationViewModel();

            var result = await unitOfWork.UserRepository.GetQuery()
                .Where(m => m.Id == signInManager.CurrentUserId)
                .Select(m => new UserInformationViewModel
                {
                    Id = m.Id,
                    UserName = m.UserName,
                    FirstName = m.FirstName,
                    LastName = m.LastName,
                    DisplayName = m.DisplayName,
                    Email = m.Email,
                    LastLoginDate = m.LastLoginDate,
                    ListUserRoles = m.Roles.Select(n => n.Role.Name)
                })
                .FirstOrDefaultAsync();

            return result;
        }

        public static async Task<string> GetUserDisplayNameByIdAsync(IPetronasUnitOfWork unitOfWork, Guid userId)
        {
            var userFullName = await unitOfWork.UserRepository.GetQuery()
                .Where(t => t.Id == userId)
                .Select(t => t.DisplayName)
                .FirstOrDefaultAsync();

            return userFullName;
        }

        public static UserViewModel GetCurrentUserProfile(IApplicationSignInManager signInManager, IAuthenticationManager authenManager, IPetronasUnitOfWork unitOfWork)
        {
            var currentUser = authenManager.User;
            if (currentUser == null)
            {
                return null;
            }

            return unitOfWork.UserRepository.GetQuery(t => t.UserName == currentUser.Identity.Name)
                .Select(t => new UserViewModel
                {
                    FirstName = t.FirstName,
                    LastName = t.LastName,
                    Email = t.Email,
                    UserName = t.UserName,
                    DisplayName = t.DisplayName
                })
                .FirstOrDefault();
        }

        public static List<Guid> GetUserIdsBasedOnRole(IPetronasUnitOfWork unitOfWork, string userRole, Guid? opuId = null)
        {
            IQueryable<ApplicationUser> userQuery = GetQueryUserBasedOnEnterprise(unitOfWork, opuId);

            var result = userQuery.Where(u => u.Roles
                    .Any(m => m.Role.Name == userRole))
                .Select(u => u.Id)
                .Distinct()
                .ToList();

            return result;
        }

        public async static Task<List<Guid>> GetUserIdsBasedOnRoleAsync(IPetronasUnitOfWork unitOfWork, string userRole, Guid? opuId = null)
        {
            IQueryable<ApplicationUser> userQuery = GetQueryUserBasedOnEnterprise(unitOfWork, opuId);

            var result = await userQuery.Where(u => u.Roles
                    .Any(m => m.Role.Name == userRole))
                .Select(u => u.Id)
                .Distinct()
                .ToListAsync();

            return result;
        }

        private static IQueryable<ApplicationUser> GetQueryUserBasedOnEnterprise(IPetronasUnitOfWork unitOfWork, Guid? opuId)
        {
            var userQuery = unitOfWork.UserRepository.GetQuery();

            if (opuId.HasValue)
            {
                userQuery = userQuery.Where(t => t.MDEnterpriseUserMappings.Any(m => m.MDEnterpriseId == opuId.Value));
            }

            return userQuery;
        }

        public static string GetUserDisplayName(string firstName, string lastName)
        {
            return string.Format("{0} {1}", firstName, lastName);
        }

        public static async Task<string> GetAllUserDisplayNamesInList(IPetronasUnitOfWork unitOfWork, List<Guid> userIds)
        {
            var allUserFullNames = await unitOfWork.UserRepository.GetQuery()
                .Where(t => userIds.Contains(t.Id))
                .Select(t => t.DisplayName)
                .ToListAsync();

            string receiverNames = string.Join(", ", allUserFullNames);

            return receiverNames;
        }
        public static async Task<string> GetUserDisplayNameById(IPetronasUnitOfWork unitOfWork, Guid userId)
        {
            var userFullName = await unitOfWork.UserRepository.GetQuery()
                .Where(t => t.Id == userId)
                .Select(t => t.DisplayName)
                .FirstOrDefaultAsync();

            return userFullName;
        }

        public static async Task<List<Guid>> GetUserIdsFromRoleGroupProperty(IPetronasUnitOfWork unitOfWork, Guid? opuId, Guid locationId, string roleName)
        {
            var userIds = await unitOfWork.MDRoleGroupPropertyRepository.GetQuery().Where(t => t.Role.Name == roleName
                         && t.MDEnterpriseId == opuId && t.MDLocationId == locationId)
                         .SelectMany(t => t.RoleGroupPropertyUserMappings.Select(m => m.UserId)).ToListAsync();

            return userIds;
        }

    }
}
