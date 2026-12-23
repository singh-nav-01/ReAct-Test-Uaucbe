using Petronas.Core.Command;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.User;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class ValidateUserHandler : ICommandHandler<ValidateUserCommand, UserBasicInfoModel>
    {
        private readonly PetronasUserManager _userManager;

        public ValidateUserHandler(PetronasUserManager userManager)
        {
            _userManager = userManager;
        }

        public async Task<UserBasicInfoModel> ExecuteAsync(ValidateUserCommand request)
        {
            var u = await _userManager.CheckPasswordAsync(request.Username, request.Password);

            return u == null ? null : new UserBasicInfoModel(u);
        }
    }
}
