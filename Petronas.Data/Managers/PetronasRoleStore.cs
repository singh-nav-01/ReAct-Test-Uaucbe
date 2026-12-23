using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Petronas.Model.Entities.Identity;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Data.Managers
{
    public class PetronasRoleStore : RoleStore<ApplicationRole, Guid, ApplicationUserRole>, IQueryableRoleStore<ApplicationRole, Guid>
    {
        public PetronasRoleStore(PetronasDbContext context) : base(context)
        {
        }

        //auto wired by AutoFac
        public IApplicationSignInManager SignInManager { get; set; }

        public new IQueryable<ApplicationRole> Roles => base.Roles.Where(r => true);

        public override Task CreateAsync(ApplicationRole role)
        {
            return base.CreateAsync(role);
        }

        public override Task UpdateAsync(ApplicationRole role)
        {
            return base.UpdateAsync(role);
        }
    }
}
