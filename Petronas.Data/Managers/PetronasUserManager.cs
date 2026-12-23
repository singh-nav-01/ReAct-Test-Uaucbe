using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Petronas.Core.Common;
using Petronas.Core.Exception;
using Petronas.Model.Entities.Identity;
using System;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Data.Managers
{
    //TODO: Need to handle duplicated email or username
    public class PetronasUserManager : UserManager<ApplicationUser, Guid>
    {
        public PetronasUserManager(
            PetronasUserStore store,
            IdentityFactoryOptions<PetronasUserManager> options) : base(store)
        {
            // Configure validation logic for usernames
            this.UserValidator = new UserValidator<ApplicationUser, Guid>(this)
            {
                AllowOnlyAlphanumericUserNames = false,
                RequireUniqueEmail = true
            };
            // Configure validation logic for passwords
            this.PasswordValidator = new PasswordValidator
            {
                RequiredLength = 6,
                RequireNonLetterOrDigit = false,
                RequireDigit = false,
                RequireLowercase = false,
                RequireUppercase = false
            };
            var dataProtectionProvider = options.DataProtectionProvider;
            if (dataProtectionProvider != null)
            {
                this.UserTokenProvider =
                    new DataProtectorTokenProvider<ApplicationUser, Guid>(
                        dataProtectionProvider.Create("Petronas Identity"));
            }
        }

        public override IQueryable<ApplicationUser> Users
        {
            get { return base.Users.Where(u => true); }
        }

        /// <summary>
        /// Returns the user if the username and password valid.
        /// Returns null otherwise.
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public async Task<ApplicationUser> CheckPasswordAsync(string username, string password)
        {
            var user = await Users
                .SingleOrDefaultAsync(u => u.UserName == username);

            if (user == null)
            {
                return null;
            }

            var isPasswordValid = await base.CheckPasswordAsync(user, password);

            return isPasswordValid ? user : null;
        }


        public Task<bool> IsAdmin(Guid currentUserId)
        {
            return IsInRoleAsync(currentUserId, Constant.UserRole.SystemAdministrator);
        }

        public async Task<int> DeleteAllAsync(Guid[] userIds)
        {
            var users = await Users
                .Where(r => userIds.Contains(r.Id))
                .ToListAsync();

            var count = 0;
            foreach (var user in users)
            {

                await this.UpdateAsync(user);
                count++;
            }

            return count;
        }

        public override async Task<IdentityResult> UpdateAsync(ApplicationUser user)
        {
            try
            {
                return await base.UpdateAsync(user);
            }
            catch (DbEntityValidationException e)
            {
                throw new FormattedDbEntityValidationException(e);
            }
        }


    }

}
