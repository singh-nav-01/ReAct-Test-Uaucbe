using Petronas.Core.Command;
using Petronas.Core.ViewModel;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.IGA;
using Petronas.Domain.ViewModel.IGA;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.IGA
{
    public class IgaGetUserRolesHandler : BaseHandler, ICommandHandler<IgaGetUserRolesCommand, AppResult<PaginatedResult<IgaGetUserRolesDto>>>
    {

        public IgaGetUserRolesHandler(IPetronasUnitOfWork unitOfWork,
            IStorageUnitOfWork storageUnitOfWork) : base(unitOfWork)
        {
        }

        public async Task<AppResult<PaginatedResult<IgaGetUserRolesDto>>> ExecuteAsync(IgaGetUserRolesCommand request)
        {
            var query = unitOfWork.RoleGroupPropertyUserMappingRepository
                .GetQuery(t => t.UserId == request.UserId).AsNoTracking().Select(t => new IgaGetUserRolesDto
                {
                    Id = t.Id,
                    UserId = t.UserId,
                    EnterpriseId = t.RoleGroupProperty.MDEnterpriseId ?? Guid.Empty,
                    EnterpriseName = t.RoleGroupProperty.MdEnterprise.Name,
                    LocationId = t.RoleGroupProperty.MDLocationId,
                    LocationName = t.RoleGroupProperty.MdLocation.Name,
                    UserName = t.User.UserName,
                    Email = t.User.Email,
                    RoleId = t.RoleGroupProperty.RoleId,
                    RoleName = t.RoleGroupProperty.Role.Name,
                });

            var totalCount = await query.CountAsync();

            // Order By


            var items = await query.OrderBy(t => t.EnterpriseName).Skip(request.PageNumber * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            var result =
                new PaginatedResult<IgaGetUserRolesDto>(request.PageNumber, request.PageSize, totalCount, items);

            return new AppResult<PaginatedResult<IgaGetUserRolesDto>>(result);
        }
    }
}
