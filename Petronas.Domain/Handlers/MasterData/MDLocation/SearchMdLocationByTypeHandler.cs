using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDLocation;
using Petronas.Domain.ViewModel.Common;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDLocation
{
    public class SearchMdLocationByTypeHandler : BaseHandler, ICommandHandler<SearchMDLocationByTypeCommand, IEnumerable<KeyValueViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;

        public SearchMdLocationByTypeHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<IEnumerable<KeyValueViewModel>> ExecuteAsync(SearchMDLocationByTypeCommand request)
        {
            var query = unitOfWork.MDLocationRepository.GetQuery();

            if (request.IsFilterCurrentUserOpu)
            {
                query = query.Where(m => m.MDEnterpriseId == _signInManager.ListSelectedOpuIds.FirstOrDefault());
            }

            if (request.Id.HasValue)
            {
                query = query.Where(x => x.LocationTypeId == request.Id);
            }

            if (request.OpuId.HasValue)
            {
                query = query.Where(x => x.MDEnterpriseId == request.OpuId);
            }

            if (!string.IsNullOrEmpty(request.Type))
            {
                query = query.Where(c => c.LocationType.Name == request.Type);
            }

            var result = await query
                .OrderBy(x => x.Name)
                .Select(r => new KeyValueViewModel
                {
                    IdGuid = r.Id,
                    Name = r.Name
                })
                .ToListAsync();

            return result;

        }
    }
}
