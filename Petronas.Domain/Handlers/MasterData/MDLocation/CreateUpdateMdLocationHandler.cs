using Hangfire;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDLocation;
using Petronas.Domain.Helpers;
using Petronas.Domain.Jobs;
using Petronas.Model.Entities;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDLocation
{
    public class CreateUpdateMdLocationHandler : BaseHandler, ICommandHandler<CreateUpdateMDLocationCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IBackgroundJobClient _backgroundJobClient;

        public CreateUpdateMdLocationHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager, IBackgroundJobClient backgroundJobClient) : base(unitOfWork)
        {
            _signInManager = signInManager;
            _backgroundJobClient = backgroundJobClient;
        }

        public async Task<bool> ExecuteAsync(CreateUpdateMDLocationCommand request)
        {
            bool result;
            if (request.IsEdit)
                result = await UpdateMdLocation(request);
            else
                result = await CreateMdLocation(request);

            if (result)
            {
                HierarchyHelper.ClearOrganizationTree();
                _backgroundJobClient.Enqueue((IResetOrganizationTreeJob job) => job.ResetOrgTree());
            }

            return result;
        }

        private async Task<bool> CreateMdLocation(CreateUpdateMDLocationCommand request)
        {
            var enterpriseId = request.EnterpriseId.HasValue
                ? request.EnterpriseId.Value
                : _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var repository = unitOfWork.MDLocationRepository;
            // validate
            var exist = await repository.GetQuery(true)
                .AnyAsync(x => x.Name == request.Name
                && x.MDEnterpriseId == enterpriseId
                && x.LocationParentId == request.ParentLocationId);
            if (exist)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "The Location Name already exists.");
            }

            var defaultOrder = unitOfWork.MDLocationRepository.GetQuery()
                                   .Count(m => m.LocationParentId == request.ParentLocationId) + 1;

            var existLocationRoot = await repository.GetQuery(true).AnyAsync(x => x.MDEnterpriseId == enterpriseId && x.LocationParentId == null);
            if (existLocationRoot && request.ParentLocationId == null)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "The Location Root already exists.");
            }

            var entity = new Model.Entities.MDLocation
            {
                Id = request.Id,
                Name = request.Name,
                Description = request.Description,
                EmailTenantCare = request.EmailTenantCare,
                LocationParentId = request.ParentLocationId,
                IsOnShore = request.IsOnShore,
                IsPerformanceReportRequired = request.IsPerformanceReportRequired,
                IntegratedLocationId = request.IntegratedLocationId,
                MDEnterpriseId = enterpriseId,
                LocationTypeId = request.LocationTypeId,
                IsActive = request.IsActive,
                Order = defaultOrder,
                IsHideForUAUC = request.IsHideForUAUC,
                MDEnterprisePdtId = request.MDEnterprisePdtId,
                IsProcessArea = request.IsProcessArea,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
            };
            repository.Add(entity);

            await CloneUsers(entity);

            return await unitOfWork.SaveChangesAsync() > 0;
        }

        private async Task CloneUsers(Model.Entities.MDLocation location)
        {
            if (location.LocationParentId.HasValue)
            {
                var opuName = await unitOfWork.MDEnterpriseRepository.GetQuery(t => t.Id == location.MDEnterpriseId)
                    .Select(t => t.AcronymName).FirstOrDefaultAsync();
                var parentRoles =
                    await unitOfWork.MDRoleGroupPropertyRepository.GetQuery(t =>
                            t.MDLocationId == location.LocationParentId && t.IsActive).Select(t => new
                            {
                                t.Role.Name,
                                t.Role.Id,
                                UserIds = t.RoleGroupPropertyUserMappings.Where(r => r.IsActive).Select(r => r.UserId).ToList()
                            })
                        .ToListAsync();
                foreach (var role in parentRoles)
                {
                    var roleGroup = new Model.Entities.MDRoleGroupProperty
                    {
                        Id = Guid.NewGuid(),
                        Description = $"{opuName}_{location.Name}_{role.Name}",
                        MDLocationId = location.Id,
                        Name = $"{opuName}_{location.Name}_{role.Name}",
                        IsActive = true,
                        MDEnterpriseId = location.MDEnterpriseId,
                        RoleId = role.Id,
                    };
                    unitOfWork.MDRoleGroupPropertyRepository.Add(roleGroup);
                    foreach (var userId in role.UserIds)
                    {
                        var userRoleGroup = new RoleGroupPropertyUserMapping
                        {
                            Id = Guid.NewGuid(),
                            UserId = userId,
                            IsActive = true,
                            RoleGroupPropertyId = roleGroup.Id
                        };
                        unitOfWork.RoleGroupPropertyUserMappingRepository.Add(userRoleGroup);
                    }
                }
            }
        }

        private async Task<bool> UpdateMdLocation(CreateUpdateMDLocationCommand request)
        {
            var id = request.Id;
            var repository = unitOfWork.MDLocationRepository;
            var enterpriseId = request.EnterpriseId.HasValue
                ? request.EnterpriseId.Value
                : _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var exist = await repository.GetQuery(true)
                .AnyAsync(x => x.Name == request.Name
                && x.MDEnterpriseId == enterpriseId
                && x.LocationParentId == request.ParentLocationId
                && x.Id != id);

            if (exist)
                throw new ArgumentException(Constant.ErrorFromServer + "The Location Name already exists.");

            var entity = await repository.GetQuery(true).SingleOrDefaultAsync(i => i.Id == id);
            if (entity == null)
                return false;  //no entity found

            //if (request.MDEnterprisePdtId != null && request.MDEnterprisePdtId != entity.MDEnterprisePdtId)
            //{
            //    var uaucReportLocationChanged = unitOfWork.UAUCReportRepository.GetQuery().Where(r => r.LocationId == entity.Id).ToList();
            //    if (uaucReportLocationChanged != null && uaucReportLocationChanged.Any())
            //    {
            //        foreach (var report in uaucReportLocationChanged)
            //        {
            //            report.MDEnterprisePdtId = request.MDEnterprisePdtId;
            //            unitOfWork.UAUCReportRepository.Update(report);
            //        }
            //    }
            //}

            entity.Name = request.Name;
            entity.IsOnShore = request.IsOnShore;
            entity.Description = request.Description;
            entity.EmailTenantCare = request.EmailTenantCare;
            entity.LocationTypeId = request.LocationTypeId;
            entity.LocationParentId = request.ParentLocationId;
            entity.IsPerformanceReportRequired = request.IsPerformanceReportRequired;
            entity.IntegratedLocationId = request.IntegratedLocationId;
            entity.IsActive = request.IsActive;
            entity.IsHideForUAUC = request.IsHideForUAUC;
            entity.MDEnterprisePdtId = request.MDEnterprisePdtId;
            entity.IsProcessArea = request.IsProcessArea;
            entity.StartDate = request.StartDate;
            entity.EndDate = request.EndDate;
            //repository.Update(entity);

            return await unitOfWork.SaveChangesAsync() > 0;
        }
    }
}
