using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDMobileVersion;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDMobileVersion
{
    public class GetMobileVersionByIdHandler : BaseHandler, ICommandHandler<GetMobileVersionCommand, MDMobileVersionViewModel>
    {
        public GetMobileVersionByIdHandler(IPetronasUnitOfWork unitOfWork, PetronasUserManager userManager, IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public MDMobileVersionViewModel Execute(GetMobileVersionCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<MDMobileVersionViewModel> ExecuteAsync(GetMobileVersionCommand request)
        {
            var mobileVersion = await unitOfWork.MDMobileVersionRepository.GetByIdAsync(request.Id);

            var result = new MDMobileVersionViewModel()
            {
                Platform = mobileVersion.Platform,
                Version = mobileVersion.Version
            };

            return result;

        }
    }
}
