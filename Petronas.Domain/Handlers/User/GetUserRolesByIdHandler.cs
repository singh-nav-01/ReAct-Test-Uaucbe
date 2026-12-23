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
    public class GetUserRolesByIdHandler : BaseHandler, ICommandHandler<GetUserRolesByIdCommand, UserInformationViewModel>
    {
        public GetUserRolesByIdHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<UserInformationViewModel> ExecuteAsync(GetUserRolesByIdCommand request)
        {
            var result = await unitOfWork.UserRepository.GetQuery()
                .Where(m => m.Id == request.Id)
                .Select(m => new UserInformationViewModel()
                {
                    Id = m.Id,
                    UserName = m.UserName,
                    Email = m.Email,
                    FirstName = m.FirstName,
                    LastName = m.LastName,
                    DisplayName = m.DisplayName,
                    LastLoginDate = m.LastLoginDate,
                    ListUserRoles = m.Roles.Select(s => s.Role.Name)
                })
                .FirstOrDefaultAsync();

            if (result == null) throw new Exception("Not Found");

            return result;
        }
    }
}
