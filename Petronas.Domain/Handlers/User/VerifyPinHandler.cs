using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.User;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class VerifyPinHandler : BaseHandler, ICommandHandler<VerifyPinCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;

        public VerifyPinHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(
        unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<bool> ExecuteAsync(VerifyPinCommand request)
        {
            var userId = _signInManager.CurrentUserId;
            var hashPinInDb = await unitOfWork.UserRepository.GetQuery(false).Where(u => u.Id == userId).Select(u => u.Pin)
            .FirstOrDefaultAsync();

            var hashPin = request.Pin;

            if (hashPin == null)
            {
                return false;
            }

            if (!hashPin.Equals(hashPinInDb))
            {
                return false;
            }

            return true;
        }
    }
}
