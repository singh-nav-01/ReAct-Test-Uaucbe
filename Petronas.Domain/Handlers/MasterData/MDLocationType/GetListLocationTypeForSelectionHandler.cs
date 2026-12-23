using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.MDLocationType;
using Petronas.Domain.ViewModel.Common;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDLocationType
{
    public class GetListLocationTypeForSelectionHandler : BaseHandler, ICommandHandler<GetLocationTypesCommand, IEnumerable<KeyValueViewModel>>
    {
        public GetListLocationTypeForSelectionHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }
        public async Task<IEnumerable<KeyValueViewModel>> ExecuteAsync(GetLocationTypesCommand request)
        {
            var query = unitOfWork.MDLocationTypeRepository.GetQuery(request.IncludeInactive);

            var result = await query.OrderBy(t => t.Name).Select(t => new KeyValueViewModel
            {
                IdGuid = t.Id,
                Name = t.Name,
            }).ToListAsync();

            return result;
        }
    }
}
