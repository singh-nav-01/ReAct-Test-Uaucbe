using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.User;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class UpdateUserProfileAvatarHandler : BaseHandler, ICommandHandler<UpdateProfileAvatarCommand, bool>
    {
        public UpdateUserProfileAvatarHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public async Task<bool> ExecuteAsync(UpdateProfileAvatarCommand request)
        {
            var existUser = await unitOfWork.UserRepository.GetByIdAsync(request.ReferenceId);
            if (existUser == null)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "This User Profile not exists.");
            }

            existUser.ThumbnailPhoto = request.FileData;
            await unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
