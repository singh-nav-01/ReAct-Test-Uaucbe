using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Petronas.Model.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Data.Managers
{
    public class PetronasRoleManager : RoleManager<ApplicationRole, Guid>
    {
        public PetronasRoleManager(
            PetronasRoleStore roleStore,
            IdentityFactoryOptions<PetronasRoleManager> options) : base(roleStore)  //,IOwinContext context
        {
        }

        public const string SEPARATOR = "|@|";

        public override IQueryable<ApplicationRole> Roles => base.Roles.Where(r => !r.IsDeleted);

        public override Task<IdentityResult> DeleteAsync(ApplicationRole role)
        {
            role.Name = $"{role.Name}{SEPARATOR}{role.Id}";

            return base.UpdateAsync(role);
        }

        public async Task<int> DeleteAllAsync(Guid[] roleIds)
        {
            var roles = await Roles
                .Where(r => roleIds.Contains(r.Id))
                .ToListAsync();

            var count = 0;
            foreach (var role in roles)
            {
                var status = await this.DeleteAsync(role);

                if (status.Succeeded)
                {
                    count++;
                }
            }

            return count;
        }

        public Task<ApplicationRole> FindByNameAndOrganizationAsync(string roleName)
        {
            return Roles.SingleOrDefaultAsync(r => r.Name == roleName);
        }

        public async Task<IList<ApplicationRole>> FindByUserIdAsync(Guid userid)
        {

            var roles = await Roles
                .Where(r => r.Users.Any(u => u.UserId == userid))
                .ToListAsync();

            return roles;
        }

    }
}
