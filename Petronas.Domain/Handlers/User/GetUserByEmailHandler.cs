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
    public class GetUserByEmailHandler : BaseHandler, ICommandHandler<GetByEmailCommand, UserViewModel>
    {
        public GetUserByEmailHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<UserViewModel> ExecuteAsync(GetByEmailCommand request)
        {
            var result = await unitOfWork.UserRepository.GetQuery()
                .Where(s => s.Email == request.Email)
                .Select(m => new UserViewModel
                {
                    Id = m.Id,
                    UserName = m.UserName,
                    FirstName = m.FirstName,
                    LastName = m.LastName,
                    DisplayName = m.DisplayName,
                    Email = m.Email,
                    LastLoginDate = m.LastLoginDate,
                    UserRole = string.Join(",", m.Roles.Select(n => n.Role.Name))
                })
                .FirstOrDefaultAsync();

            if (result != null)
            {
                return result;
            }
            throw new Exception("Not Found");
        }
    }
}
