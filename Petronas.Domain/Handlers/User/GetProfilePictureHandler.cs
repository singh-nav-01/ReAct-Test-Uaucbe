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
    public class GetProfilePictureHandler : BaseHandler, ICommandHandler<GetProfilePictureCommand, UserPhotoViewModel>
    {
        public GetProfilePictureHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public async Task<UserPhotoViewModel> ExecuteAsync(GetProfilePictureCommand request)
        {
            var photoViewModel = await unitOfWork.UserRepository.GetQuery(d => d.Id == request.UserId)
                .Select(d => new UserPhotoViewModel
                {
                    Id = d.Id,
                    UserName = d.UserName,
                    ThumbnailPhoto = d.ThumbnailPhoto
                })
                .FirstOrDefaultAsync();

            return photoViewModel;
        }
    }
}
