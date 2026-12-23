using Petronas.Core.Command;
using Petronas.Core.Model;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.User;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class GetUserInformationHandler : BaseHandler, ICommandHandler<GetUserInformationCommand, UserInformationClaimModel>
    {
        private readonly IApplicationSignInManager _signInManager;

        public GetUserInformationHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<UserInformationClaimModel> ExecuteAsync(GetUserInformationCommand request)
        {
            return _signInManager.CurrentUser;
        }
    }
}