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
    public class GetAllOrgUnitHandler : BaseHandler, ICommandHandler<GetAllOrgUnitCommand, IEnumerable<KeyValueViewModel>>
    {
        public GetAllOrgUnitHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<IEnumerable<KeyValueViewModel>> ExecuteAsync(GetAllOrgUnitCommand request)
        {
            var result = await unitOfWork.OracleOrganizationUnitRepository.GetQuery()
                .Select(e => new KeyValueViewModel
                {
                    Id = e.Oid,
                    Name = e.Name
                })
                .ToListAsync();

            return result;
        }
    }
}
