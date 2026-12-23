using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.User;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class UpdateLastLoginEnterpriseHandler : BaseHandler, ICommandHandler<UpdateLastLoginEnterpriseCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly PetronasUserManager _userManager;

        public UpdateLastLoginEnterpriseHandler(IPetronasUnitOfWork unitOfWork,
           PetronasUserManager userManager,
           IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public async Task<bool> ExecuteAsync(UpdateLastLoginEnterpriseCommand request)
        {
            var user = await unitOfWork.UserRepository.GetQuery(true).Where(m => m.Id == _signInManager.CurrentUserId).FirstOrDefaultAsync();

            if (user == null)
            {
                return false;
            }

            user.LastLoginEnterpriseId = request.LastLoginEnterpriseId;

            await unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
