using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.User;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class CreatePinHandler : BaseHandler, ICommandHandler<CreatePinCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;

        public CreatePinHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(
        unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<bool> ExecuteAsync(CreatePinCommand request)
        {

            var userId = _signInManager.CurrentUserId;
            var user = await unitOfWork.UserRepository.GetQuery(false).Where(u => u.Id == userId).FirstOrDefaultAsync();

            if (user == null)
            {
                throw new Exception("The User is null");
            }

            if (user.Pin != null)
            {
                throw new Exception("The pin of user is existed");
            }
            user.Pin = request.Pin;
            await unitOfWork.UserRepository.UpdateAsync(user);

            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
