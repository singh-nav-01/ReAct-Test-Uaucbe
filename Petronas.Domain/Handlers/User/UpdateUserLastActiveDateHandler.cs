
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.User;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class UpdateUserLastActiveDateHandler : BaseHandler, ICommandHandler<UpdateUserLastActiveDateCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;

        public UpdateUserLastActiveDateHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<bool> ExecuteAsync(UpdateUserLastActiveDateCommand request)
        {
            if (_signInManager is null || string.IsNullOrEmpty(_signInManager.CurrentUserName))
                return true;
            var user = await unitOfWork.UserRepository.GetByIdAsync(_signInManager.CurrentUserId);
            if (user == null) return true;
            user.LastActiveDate = DateTime.Now;
            unitOfWork.UserRepository.UpdateWithoutLog(user);
            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
