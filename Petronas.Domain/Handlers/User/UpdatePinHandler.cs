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
    public class UpdatePinHandler : BaseHandler, ICommandHandler<UpdatePinCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;

        public UpdatePinHandler(IPetronasUnitOfWork uniOfWork, IApplicationSignInManager signInManager) :
        base(uniOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<bool> ExecuteAsync(UpdatePinCommand request)
        {
            var userId = _signInManager.CurrentUserId;
            var user = await unitOfWork.UserRepository.GetQuery(false).Where(u => u.Id == userId).FirstOrDefaultAsync();

            if (user == null)
            {
                throw new Exception("The user is null");
            }

            user.Pin = request.Pin;
            await unitOfWork.UserRepository.UpdateAsync(user);
            await unitOfWork.SaveChangesAsync();
            return true;
        }

    }
}
