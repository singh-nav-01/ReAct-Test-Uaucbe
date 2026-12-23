using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.UserRole;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UserRole
{
    public class GetAllUserRoleHandler : BaseHandler, ICommandHandler<GetAllUserRoleCommand, List<UserRoleViewModel>>
    {
        public GetAllUserRoleHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        public async Task<List<UserRoleViewModel>> ExecuteAsync(GetAllUserRoleCommand request)
        {
            var result = await unitOfWork.RoleRepository.GetQuery()
                .Where(d => !request.IsExceptAdmin || d.Name != Constant.UserRole.SystemAdministrator)
                .OrderBy(r => r.Name)
                .Select(e => new UserRoleViewModel
                {
                    Id = e.Id,
                    Description = e.Description,
                    Name = e.Name
                })
                .ToListAsync();

            return result;
        }
    }
}
