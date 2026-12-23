using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.RoleGroupProperty;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.MasterData;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDRoleGroupProperty
{
    public class SearchRoleGroupPropertyHandler : BaseHandler, ICommandHandler<SearchRoleGroupPropertyCommand, PaginatedResult<RoleGroupPropertyViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;

        public SearchRoleGroupPropertyHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager) :
                base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<PaginatedResult<RoleGroupPropertyViewModel>> ExecuteAsync(
            SearchRoleGroupPropertyCommand request)
        {
            var selectedOpuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();
            var pageIndex = request.PageNumber;
            var q = unitOfWork.MDRoleGroupPropertyRepository.GetQuery(true);

            //  Search
            q = q.Where(c => c.MDEnterpriseId == selectedOpuId);

            if (!string.IsNullOrWhiteSpace(request.Keyword))
                q = q.Where(c => c.Name.Contains(request.Keyword));

            if (request.MdLocationId.HasValue)
                q = q.Where(c => c.MDLocationId == request.MdLocationId);

            if (request.RoleId.HasValue)
                q = q.Where(c => c.RoleId == request.RoleId);

            var totalCount = await q.CountAsync();

            var query = q.Select(e => new RoleGroupPropertyViewModel
            {
                Id = e.Id,
                Name = e.Name,
                Description = e.Description,
                LocationName = e.MdLocation.Name,
                MdLocationId = e.MDLocationId,
                RoleId = e.RoleId,
                RoleName = e.Role.Name,
                UpdatedAt = e.UpdatedAt,
                UpdatedBy = e.UpdatedBy.DisplayName,
                IsActive = e.IsActive,
            });

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                query = query.OrderBy(o => o.Name);

            var result = await query.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize).ToListAsync();

            return new PaginatedResult<RoleGroupPropertyViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}