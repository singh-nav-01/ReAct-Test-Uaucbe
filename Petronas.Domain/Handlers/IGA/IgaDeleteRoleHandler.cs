using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.ViewModel;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Helpers;
using Petronas.Model.Entities;
using UserHelper = Petronas.Domain.Helpers.UserHelper;

namespace Petronas.Domain.Handlers.IGA
{
    public class IgaDeleteRoleCommand : Core.Command.ICommand
    {
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
        public Guid? MdEnterpriseId { get; set; }
        public Guid? LocationId { get; set; }
        public bool IsChildInherited { get; set; }

    }



    public class IgaDeleteRoleHandler : BaseHandler, ICommandHandler<IgaDeleteRoleCommand, AppResult<bool>>
    {
        public IgaDeleteRoleHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<AppResult<bool>> ExecuteAsync(IgaDeleteRoleCommand request)
        {
            var errors = new List<string>();

            var location = new MDLocation();
            var isLocationUser = false;
            var role = await unitOfWork.RoleRepository.GetByIdAsync(request.RoleId);
            if (role is null)
            {
                errors.Add("Role not found");
            }
            else
            {
                isLocationUser = role.Name == Constant.UserRole.UAUCEndorser ||
                                 role.Name == Constant.UserRole.UAUCResumptionAuthority;
            }

            var user = await unitOfWork.UserRepository.GetByIdAsync(request.UserId);
            if (user is null)
            {
                errors.Add("User not found");
            }
            if (!request.MdEnterpriseId.HasValue && !request.LocationId.HasValue)
            {
                errors.Add("Please specify the MDEnterpriseId or LocationId field");
            }
            if (request.MdEnterpriseId.HasValue)
            {
                var opu = await unitOfWork.MDEnterpriseRepository.GetByIdAsync(request.MdEnterpriseId.Value);
                if (opu is null)
                {
                    errors.Add("Opu not found");
                }
            }
            if (request.LocationId.HasValue)
            {
                location = await unitOfWork.MDLocationRepository.GetByIdAsync(request.LocationId.Value);
                if (location is null)
                {
                    errors.Add("Location not found");
                }
                else
                {
                    request.MdEnterpriseId = location.MDEnterpriseId;
                }
            }

            if (errors.Any())
            {
                return AppResult<bool>.Fail(errors);
            }

            var lstOpuIds = new List<Guid> { request.MdEnterpriseId.Value };
            var lstLocationIds = new List<Guid>();
            if (request.LocationId.HasValue)
            {
                lstLocationIds.Add(request.LocationId.Value);
            }

            await UserHelper.AddUserRole(unitOfWork, request.UserId, request.RoleId);

            if (request.IsChildInherited)
            {
                if (request.LocationId.HasValue && location != null)
                {
                    var lstLocations = await unitOfWork.MDLocationRepository
                        .GetQuery(t => t.MDEnterpriseId == location.MDEnterpriseId).Select(t =>
                            new LocationParentIdModel { Id = t.Id, LocationParentId = t.LocationParentId }).ToListAsync();
                    if (isLocationUser)
                    {
                        var childLocationIds =
                            EnterpriseLocationHelper.GetAllChildLocationIds(lstLocations, request.LocationId.Value,
                                lstLocationIds);
                        lstLocationIds = lstLocationIds.Distinct().ToList();
                    }
                }
                else
                {
                    var lstOpus = await unitOfWork.MDEnterpriseRepository
                        .GetQuery().Select(t =>
                            new OpuParentIdModel() { Id = t.Id, ParentId = t.EnterpriseParentId }).ToListAsync();
                    var lstChildOpuIds =
                        EnterpriseLocationHelper.GetAllChildOpuIds(lstOpus, request.MdEnterpriseId.Value, lstOpuIds);
                    if (isLocationUser)
                    {
                        lstLocationIds.AddRange(await unitOfWork.MDLocationRepository
                            .GetQuery(t => lstChildOpuIds.Contains(t.MDEnterpriseId)).Select(t => t.Id).ToListAsync());
                    }
                }
            }
            if (!request.LocationId.HasValue)
            {
                unitOfWork.RoleGroupPropertyUserMappingRepository.Delete(t => t.RoleGroupProperty.RoleId == role.Id && t.UserId == t.UserId && lstOpuIds.Contains(t.RoleGroupProperty.MDEnterpriseId.Value) && !t.RoleGroupProperty.MDLocationId.HasValue);
            }
            else
            {
                unitOfWork.RoleGroupPropertyUserMappingRepository.Delete(t => t.RoleGroupProperty.RoleId == role.Id && t.UserId == t.UserId && lstLocationIds.Contains(t.RoleGroupProperty.MDLocationId.Value));
            }

            var existRole = await unitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery(t => t.RoleGroupProperty.RoleId == role.Id && t.UserId == t.UserId).AnyAsync();
            //Remove UserRole if no more
            if (!existRole)
            {
                await unitOfWork.UserRepository.RemoveRolesFromUser(request.UserId, new List<string>() { role.Name });
            }

            await unitOfWork.SaveChangesAsync();

            return AppResult<bool>.Ok(true);
        }

    }
}
