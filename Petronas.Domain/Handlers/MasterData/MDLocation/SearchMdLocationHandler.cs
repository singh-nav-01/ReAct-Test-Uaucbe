using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.MasterData;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDLocation
{
    public class SearchMdLocationHandler : BaseHandler, ICommandHandler<SearchCommand, PaginatedResult<MdLocationViewModel>>
    {
        public SearchMdLocationHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {

        }

        public async Task<PaginatedResult<MdLocationViewModel>> ExecuteAsync(SearchCommand request)
        {
            var pageIndex = request.PageNumber;

            var repository = unitOfWork.MDLocationRepository;
            var q = repository.GetQuery(true);

            if (!string.IsNullOrWhiteSpace(request.Keyword))
                q = q.Where(c => c.Name.Contains(request.Keyword));

            if (request.IsActive.HasValue)
                q = q.Where(c => c.IsActive == request.IsActive.Value);

            var lstOpu = unitOfWork.MDEnterpriseRepository.GetQuery(true);
            var lstLocationType = unitOfWork.EnumerationItemRepository.GetQuery(true);

            var lstLocation = q.Join(
                   lstOpu,
                   location => location.MDEnterpriseId,
                   opu => opu.Id,
                   (location, opu) => new { Location = location, Opu = opu })
                .Join(
                    lstLocationType,
                    loc => loc.Location.LocationTypeId,
                    locationtype => locationtype.Id,
                    (loc, locationtype) => new { loc.Location, loc.Opu, LocationType = locationtype })
                .Select(c => new
                {
                    c.Location.Id,
                    c.Location.IsActive,
                    c.Location.UpdatedBy,
                    c.Location.UpdatedAt,
                    c.Location.Description,
                    c.Location.Name,
                    LocationTypeName = c.LocationType.Name,
                    OpuName = c.Opu.Name,
                    c.Location.IsHideForUAUC,
                });

            var totalCount = await lstLocation.CountAsync();

            var query = lstLocation.Select(s => new MdLocationViewModel
            {
                Id = s.Id,
                IsActive = s.IsActive,
                UpdatedBy = s.UpdatedBy.DisplayName,
                UpdatedAt = s.UpdatedAt,
                Description = s.Description,
                Name = s.Name,
                LocationTypeName = s.LocationTypeName,
                OpuName = s.OpuName,
                IsHideForUAUC = s.IsHideForUAUC
            });

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                query = query.OrderBy(o => o.Name);

            var results = await query.Skip(pageIndex * request.PageSize)
                                     .Take(request.PageSize)
                                     .ToListAsync();

            return new PaginatedResult<MdLocationViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    totalCount,
                    results);
        }
    }
}
