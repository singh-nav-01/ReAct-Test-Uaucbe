using Microsoft.AspNet.Identity.EntityFramework;
using Petronas.Model.Entities.Identity;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Data.Managers
{
    public class PetronasUserStore : UserStore<ApplicationUser, ApplicationRole, Guid, ApplicationUserLogin, ApplicationUserRole, ApplicationUserClaim>
    {
        public PetronasUserStore(PetronasDbContext context) : base(context)
        {
        }

        //auto wired by AutoFac
        public IApplicationSignInManager SignInManager { get; set; }

        public new IQueryable<ApplicationUser> Users => base.Users.Where(r => true);

        public override Task CreateAsync(ApplicationUser user)
        {

            return base.CreateAsync(user);
        }

        public override Task UpdateAsync(ApplicationUser user)
        {

            return base.UpdateAsync(user);
        }
    }
}
