using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.DropDownList;
using Petronas.Domain.ViewModel.Common;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.DropDownList
{
    public class GetUserRoleLocationMappingHandler : BaseHandler, ICommandHandler<GetUserRoleLocationMappingCommand, IEnumerable<KeyValueViewModel>>
    {
        public GetUserRoleLocationMappingHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        public async Task<IEnumerable<KeyValueViewModel>> ExecuteAsync(GetUserRoleLocationMappingCommand request)
        {
            var query = unitOfWork.RoleRepository
                .GetQuery()
                .Where(x => x.Name.Equals(Constant.UserRole.UAUCEndorser) ||
                            x.Name == Constant.UserRole.UAUCResumptionAuthority);

            var result = await query.OrderBy(t => t.Name).Select(t => new KeyValueViewModel
            {
                IdGuid = t.Id,
                Name = t.Name,
            }).ToListAsync();

            return result;
        }
    }
}