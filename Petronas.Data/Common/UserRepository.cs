using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Model.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Data.Common
{
    public class UserRepository : MdRepository<ApplicationUser>, IUserRepository
    {
        private readonly UserManager<ApplicationUser, Guid> _userManager;
        private readonly IUserIdentity _currentUser;

        public UserRepository(PetronasDbContext dataContext, IUserIdentity currentUser)
            : base(dataContext, currentUser)
        {
            _currentUser = currentUser;
            _userManager = new UserManager<ApplicationUser, Guid>(new UserStore<ApplicationUser, ApplicationRole, Guid, ApplicationUserLogin, ApplicationUserRole, ApplicationUserClaim>(dataContext));
            _userManager.UserValidator = new UserValidator<ApplicationUser, Guid>(_userManager)
            {
                AllowOnlyAlphanumericUserNames = false,
                //RequireUniqueEmail = true
            };
        }

        public async Task<IdentityResult> CreateUserWithListRoleNames(ApplicationUser request, string password, List<string> listRoleNames)
        {
            var result = await _userManager.CreateAsync(request, password);

            if (result.Succeeded)
            {
                var roles = listRoleNames.Distinct().ToArray();
                await _userManager.AddToRolesAsync(request.Id, roles);
            }

            return result;
        }

        public async Task<ApplicationUser> FindUser(string userName, string password)
        {
            ApplicationUser user = await _userManager.FindAsync(userName, password);
            return user;
        }

        public IList<string> GetUserRole(Guid userId)
        {
            return _userManager.GetRoles(userId);
        }


        public async Task<IdentityResult> CreateAsync(ApplicationUser user)
        {
            var result = await _userManager.CreateAsync(user);
            return result;
        }

        public async Task<IdentityResult> CreateAsync(ApplicationUser user, string password,
            bool isLogIntegration = true)
        {
            //if (isLogIntegration)
            //{
            //    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, Constant.TableName.AspNetUsers,
            //        user.Id, true);
            //}

            var result = await _userManager.CreateAsync(user, password);
            return result;
        }

        public async Task<IdentityResult> UpdateAsync(ApplicationUser user)
        {
            //IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, Constant.TableName.AspNetUsers, user.Id, false);
            var result = await _userManager.UpdateAsync(user);
            return result;
        }


        public async Task<IdentityResult> AddLoginAsync(Guid userId, UserLoginInfo login)
        {
            var result = await _userManager.AddLoginAsync(userId, login);

            return result;
        }

        public Task<IdentityResult> RemoveRolesFromUser(Guid userId, string[] roleNames)
        {
            return _userManager.RemoveFromRolesAsync(userId, roleNames);
        }
        public Task<IdentityResult> RemoveRolesFromUser(Guid userId, List<string> roleNames)
        {
            return RemoveRolesFromUser(userId, roleNames.ToArray());
        }

        public Task<IdentityResult> AddRolesToUser(Guid userId, string[] roleNames)
        {
            return _userManager.AddToRolesAsync(userId, roleNames);
        }

        public async Task<IdentityResult> ResetPasswordAsync(string email, string newPassword)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user != null)
            {
                var password = _userManager.PasswordHasher.HashPassword(newPassword);
                user.PasswordHash = password;
                _userManager.RemovePassword(user.Id);
                var result = _userManager.AddPassword(user.Id, newPassword);
                //var result = await _userManager.UpdateAsync(user);
                return result;
            }

            return new IdentityResult("User not found");
        }

        public void Dispose()
        {
            _userManager.Dispose();
        }

        public override void Add(ApplicationUser entity)
        {
            //IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, Constant.TableName.AspNetUsers, entity.Id);
            base.Add(entity);
        }

        public void AddWithPassword(ApplicationUser entity)
        {
            //IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, Constant.TableName.AspNetUsers, entity.Id);
            entity.PasswordHash = _userManager.PasswordHasher.HashPassword(Constant.DefaultPassword);
            base.Add(entity);
        }

        public void AddWithoutLog(ApplicationUser entity)
        {
            base.Add(entity);
        }

        public override void Update(ApplicationUser entity)
        {
            //IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, Constant.TableName.AspNetUsers, entity.Id, false);
            base.Update(entity);
        }

        public void UpdateWithoutLog(ApplicationUser entity)
        {
            base.Update(entity);
        }
    }
}