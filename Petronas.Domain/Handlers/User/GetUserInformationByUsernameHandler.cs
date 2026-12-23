using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.User;
using Petronas.Model.Entities.Identity;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class GetUserInformationByUsernameByUsernameHandler : BaseHandler, ICommandHandler<GetUserInformationByUsernameCommand, UserInformationViewModel>
    {
        public GetUserInformationByUsernameByUsernameHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<UserInformationViewModel> ExecuteAsync(GetUserInformationByUsernameCommand request)
        {
            if (string.IsNullOrEmpty(request.Username) && string.IsNullOrEmpty(request.Email))
                return null;

            ApplicationUser user = null;
            if (!string.IsNullOrEmpty(request.Username))
            {
                user = await unitOfWork.UserRepository.GetQuery().FirstOrDefaultAsync(m => m.UserName == request.Username);
            }
            if (user == null && !string.IsNullOrEmpty(request.Email))
            {
                user = await unitOfWork.UserRepository.GetQuery().FirstOrDefaultAsync(m => m.Email == request.Email);
            }

            if(user == null)
                return null;

            return new UserInformationViewModel
                        {
                            Id = user.Id,
                            UserName = user.UserName,
                            FirstName = user.FirstName,
                            LastName = user.LastName,
                            DisplayName = user.DisplayName,
                            Email = user.Email,
                            LastLoginDate = user.LastLoginDate,
                            ListUserRoles = user.Roles.Select(n => n.Role.Name),
                            OpuIds = user.MDEnterpriseUserMappings.Select(t => t.MDEnterpriseId)
                        };
        }
    }
}