using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.RoleGroupPropertyUserMapping;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.MasterData;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDRoleGroupPropertyUserMapping
{
    public class SearchRoleGroupPropertyUserMappingHandler : BaseHandler,
        ICommandHandler
            <SearchRoleGroupPropertyUserMappingCommand, PaginatedResult<RoleGroupPropertyUserMappingViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;

        public SearchRoleGroupPropertyUserMappingHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager) :
                base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<PaginatedResult<RoleGroupPropertyUserMappingViewModel>> ExecuteAsync(
            SearchRoleGroupPropertyUserMappingCommand request)
        {
            var pageIndex = request.PageNumber;
            IQueryable<Model.Entities.RoleGroupPropertyUserMapping> q = null;
            if (request.RoleGroupPropertyId.HasValue)
            {
                q = unitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery(request.IncludeInactive);
                //Search
                if (!string.IsNullOrWhiteSpace(request.Keyword))
                {
                    q = q.Where(c => c.RoleGroupProperty.Name.Contains(request.Keyword));
                }

                q = q.Where(c => c.RoleGroupPropertyId == request.RoleGroupPropertyId);

            }
            else if (request.RoleId.HasValue && request.MdLocationId.HasValue)
            {
                q = unitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery(request.IncludeInactive);
                //Search
                if (!string.IsNullOrWhiteSpace(request.Keyword))
                {
                    q = q.Where(c => c.RoleGroupProperty.Name.Contains(request.Keyword));
                }

                q = q.Where(c => c.RoleGroupProperty.MDLocationId == request.MdLocationId);
                q = q.Where(c => c.RoleGroupProperty.RoleId == request.RoleId);

            }
            else if (request.MdLocationId.HasValue)
            {
                q = unitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery(request.IncludeInactive);
                if (!string.IsNullOrWhiteSpace(request.Keyword))
                {
                    q = q.Where(c => c.RoleGroupProperty.Name.Contains(request.Keyword));
                }

                q = q.Where(c => c.RoleGroupProperty.MDLocationId == request.MdLocationId);
            }

            if (q == null)
            {
                return new PaginatedResult<RoleGroupPropertyUserMappingViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    0,
                    new List<RoleGroupPropertyUserMappingViewModel>());
            }

            var totalCount = await q.CountAsync();

            var query = q.Select(e => new RoleGroupPropertyUserMappingViewModel
            {
                Id = e.Id,
                RoleGroupPropertyName = e.RoleGroupProperty.Name,
                LocationName = e.RoleGroupProperty.MdLocation.Name,
                UserName = e.User.DisplayName,
                RoleName = e.RoleGroupProperty.Role.Name,
                UpdatedAt = e.UpdatedAt,
                UpdatedBy = e.UpdatedBy.DisplayName,
                IsActive = e.IsActive,
            });

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                query = query.OrderBy(o => o.RoleGroupPropertyName);

            var result = await query.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize).ToListAsync();

            return new PaginatedResult<RoleGroupPropertyUserMappingViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
