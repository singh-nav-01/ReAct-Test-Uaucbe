using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.Enumeration;
using Petronas.Domain.ViewModel.Common;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.Enumeration
{
    public class GetEnumerationItemsForSelectionHandler : BaseHandler, ICommandHandler<GetEnumerationItemsCommand, IEnumerable<KeyValueViewModel>>
    {
        public GetEnumerationItemsForSelectionHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }
        public async Task<IEnumerable<KeyValueViewModel>> ExecuteAsync(GetEnumerationItemsCommand request)
        {
            var query = unitOfWork.EnumerationItemRepository.GetQuery(request.IncludeInactive);
            if (request.EnumerationId.HasValue)
            {
                query = query.Where(t => t.EnumerationId == request.EnumerationId.Value);
            }
            else
            {
                query = query.Where(t => t.Enumeration.Name == request.EnumerationName);
            }

            var result = await query.OrderBy(t => t.Name).Select(t => new KeyValueViewModel
            {
                IdGuid = t.Id,
                Name = t.Name,
            }).ToListAsync();

            return result;
        }
    }
}
