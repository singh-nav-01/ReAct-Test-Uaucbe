using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.MasterData;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDRoleGroupPropertyUserMapping
{
    public class DeleteRoleGroupPropertyUserMappingHandler : BaseHandler,
        ICommandHandler<DeleteByIdCommand, RoleGroupPropertyUserMappingViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;

        public DeleteRoleGroupPropertyUserMappingHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<RoleGroupPropertyUserMappingViewModel> ExecuteAsync(DeleteByIdCommand request)
        {
            var entity = await unitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery(true)
                .SingleOrDefaultAsync(i => i.Id == request.Id);
            if (entity == null) return null; //no entity found
            var locationId = entity.RoleGroupProperty.MDLocationId;
            if (locationId.HasValue)
            {
                var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();
                var lstLocations = await unitOfWork.MDLocationRepository.GetQuery(t => t.MDEnterpriseId == opuId)
                    .Select(
                        t => new
                        {
                            t.Id,
                            t.LocationParentId,
                            t.Name
                        }).ToListAsync();

                var lstMappings = lstLocations.Select(t => new LocationParentIdModel()
                {
                    Id = t.Id,
                    LocationParentId = t.LocationParentId
                }).ToList();

                var lstLocationIds = new List<Guid>();

                lstLocationIds = EnterpriseLocationHelper.GetAllChildLocationIds(lstMappings, locationId.Value,
                    lstLocationIds);

                var roleId = entity.RoleGroupProperty.RoleId;
                var userId = entity.UserId;

                var lstRoleGroupPropertyIds = await unitOfWork.MDRoleGroupPropertyRepository.GetQuery(t =>
                        t.RoleId == roleId && lstLocationIds.Contains(t.MDLocationId.Value)).Select(t => t.Id)
                    .ToListAsync();
                unitOfWork.RoleGroupPropertyUserMappingRepository.Delete(t =>
                    lstRoleGroupPropertyIds.Contains(t.RoleGroupPropertyId) && t.UserId == userId);
                //foreach (var item in lstDeleted)
                //{
                //    item.IsDeleted = true;
                //    unitOfWork.RoleGroupPropertyUserMappingRepository.Update(item);
                //}
            }

            entity.IsDeleted = true;
            unitOfWork.RoleGroupPropertyUserMappingRepository.Update(entity);
            await unitOfWork.SaveChangesAsync();

            return new RoleGroupPropertyUserMappingViewModel();
        }
    }
}