using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.User;
using Petronas.Domain.ViewModel.User;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    class ResetPinHandler : BaseHandler, ICommandHandler<ResetPinCommand, ResetPinViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;

        public ResetPinHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(
        unitOfWork)
        {
            _signInManager = signInManager;
        }
        public async Task<ResetPinViewModel> ExecuteAsync(ResetPinCommand request)
        {
            if (request.UserId == null)
            {
                request.UserId = _signInManager.CurrentUserId;
            }

            var user = await unitOfWork.UserRepository.GetQuery()
              .Where(u => u.Id == request.UserId).FirstOrDefaultAsync();

            user.Pin = request.Pin;
            await unitOfWork.UserRepository.UpdateAsync(user);
            await unitOfWork.SaveChangesAsync();
            return new ResetPinViewModel()
            {
                NewPin = user.Pin,
                IsSuccess = true
            };
        }
    }
}
