using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.DropDownList;
using Petronas.Domain.ViewModel.Common;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.DropDownList
{
    public class GetUsersByRoleAndEnterpriseHandler : BaseHandler, ICommandHandler<GetUsersByRoleAndEnterpriseCommand, List<KeyValueViewModel>>
    {
        public GetUsersByRoleAndEnterpriseHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {}

        public async Task<List<KeyValueViewModel>> ExecuteAsync(GetUsersByRoleAndEnterpriseCommand request)
        {
            var users = from rol in unitOfWork.RoleRepository.GetQuery(t => t.Name == request.RoleName)
                            join rgp in unitOfWork.MDRoleGroupPropertyRepository.GetQuery().Where(x =>
                                    x.MDEnterpriseId == request.EnterpriseId && x.MDLocationId == request.LocationId)
                                on rol.Id equals rgp.RoleId
                            join rgum in unitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery()
                                on rgp.Id equals rgum.RoleGroupPropertyId
                            join user in unitOfWork.UserRepository.GetQuery()
                                on rgum.UserId equals user.Id
                            select new KeyValueViewModel
                            {
                                IdGuid = user.Id,
                                Name = user.DisplayName,
                                EmailUser = user.Email
                            };
            var result = await users.Distinct().OrderBy(x => x.Name).ToListAsync();
            return result;
        }
    }
}