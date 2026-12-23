using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDLocation;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.Common;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDLocation
{
    public class SearchMdLocationWithEndorserByEnterpriseHandler : BaseHandler,
        ICommandHandler<GetLocationTreeByEnterpriseCommand, LocationMinimumTreeNodeWithEndorserViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;

        private const string LocationQuery = @"SELECT l.Id,
       l.Name,
       l.LocationParentId,
       l.MDEnterpriseId,
       u.DisplayName,
       u.Id [UserId],
       role.Name [RoleName]
FROM dbo.MDLocation l
    LEFT JOIN dbo.MDRoleGroupProperty r
        ON l.Id = r.MDLocationId AND r.IsActive = 1 AND r.IsDeleted = 0
    LEFT JOIN dbo.AspNetRoles role
        ON r.RoleId = role.Id
    LEFT JOIN dbo.RoleGroupPropertyUserMapping m
        ON r.Id = m.RoleGroupPropertyId AND m.IsActive = 1 AND m.IsDeleted = 0
    LEFT JOIN dbo.AspNetUsers u
        ON m.UserId = u.Id AND u.IsDeleted = 0 AND u.IsActive = 1
WHERE l.IsDeleted = 0
      AND l.IsActive = 1
      AND
      (
          l.IsHideForUAUC IS NULL
          OR l.IsHideForUAUC = 0
      )
      AND l.Name <> 'Home'
      AND
      (
          role.Name IS NULL
          OR role.Name <> 'UAUC Reporter'
      )
      AND l.MDEnterpriseId = '{0}'
--AND u.DisplayName IS null
GROUP BY l.Id,
         l.Name,
         l.[Order],
         l.MDEnterpriseId,
         l.LocationParentId,
         role.Name,
         u.DisplayName,
         u.Id
ORDER BY l.[Order],
         l.Name;";

        public SearchMdLocationWithEndorserByEnterpriseHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<LocationMinimumTreeNodeWithEndorserViewModel> ExecuteAsync(GetLocationTreeByEnterpriseCommand request)
        {
            var enterpriseId = request.EnterpriseId.HasValue
                ? request.EnterpriseId.Value
                : _signInManager.ListSelectedOpuIds.FirstOrDefault();

            if (request.UaucReportId.HasValue)
            {
                var report = unitOfWork.UAUCReportRepository.GetById(request.UaucReportId.Value);
                if (report != null)
                {
                    enterpriseId = report.MDEnterpriseId;
                }
            }

            bool isGetLocationForBu = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .AnyAsync(t => t.Id == enterpriseId && t.EnterpriseType.Name == Constant.EnterpriseType.BusinessUnit);

            if (isGetLocationForBu)
            {
                return await GetLocationForBu(request, enterpriseId);
            }

            var query = unitOfWork.MDLocationRepository.GetQuery(request.IncludeInactive)
                .Where(t => t.MDEnterpriseId == enterpriseId);

            if (request.IsFilterForUauc)
            {
                query = query.Where(t => t.IsHideForUAUC != true);
            }

            if (!string.IsNullOrEmpty(request.Type))
            {
                query = query.Where(t => t.LocationType.Name == request.Type);
            }

            var sqlResults = unitOfWork.SqlQuery<LocationSqlResult>(string.Format(LocationQuery, enterpriseId));

            var lstLocations = sqlResults.GroupBy(t => t.Id).Select(
                t => new LocationMinimumTreeNodeWithEndorserViewModel
                {
                    Id = t.Key,
                    Name = t.FirstOrDefault().Name,
                    ParentId = t.FirstOrDefault().LocationParentId,
                    Endorsers = t.Where(x => x.RoleName == Constant.UserRole.UAUCEndorser).Select(e =>
                        new LocationEndorserViewModel
                        {
                            Name = e.DisplayName,
                            IdGuid = e.UserId
                        }).ToList(),
                    ResumptionAuthorities = t.Where(x => x.RoleName == Constant.UserRole.UAUCResumptionAuthority)
                        .Select(e =>
                            new LocationEndorserViewModel
                            {
                                Name = e.DisplayName,
                                IdGuid = e.UserId
                            }).ToList(),
                }
            ).ToList();

            return GetLocationTree(lstLocations);
        }

        private LocationMinimumTreeNodeWithEndorserViewModel GetLocationTree(List<LocationMinimumTreeNodeWithEndorserViewModel> lstLocations)
        {
            var result = lstLocations
                .Where(m => m.ParentId == null) //m.LocationType == Constant.LocationTree.Root
                .Select(r => new LocationMinimumTreeNodeWithEndorserViewModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    ParentId = Guid.Empty,
                    Endorsers = r.Endorsers,
                    ResumptionAuthorities = r.ResumptionAuthorities
                })
                .FirstOrDefault();


            if (result != null)
            {
                result.Children = GetChildLocation(lstLocations, result);
            }

            return result;
        }

        private List<LocationMinimumTreeNodeWithEndorserViewModel> GetChildLocation(
            List<LocationMinimumTreeNodeWithEndorserViewModel> lstLocations,
            LocationMinimumTreeNodeWithEndorserViewModel parentNode)
        {
            var lstChild = lstLocations
                .Where(l => l.ParentId == parentNode.Id)
                //.OrderBy(m => m.Order)
                //.ThenBy(m => m.Name)
                .Select(r => new LocationMinimumTreeNodeWithEndorserViewModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    ParentId = parentNode.Id,
                    Endorsers = r.Endorsers,
                    ResumptionAuthorities = r.ResumptionAuthorities
                })
                .ToList();

            if (lstChild.Any())
            {
                parentNode.Children = lstChild;

                Parallel.ForEach(lstChild, child => { GetChildLocation(lstLocations, child); });

                //foreach (var child in lstChild)
                //{
                //    await GetChildLocation(lstLocations, child);
                //}
            }

            return lstChild;

        }

        private async Task<LocationMinimumTreeNodeWithEndorserViewModel> GetLocationForBu(
            GetLocationTreeByEnterpriseCommand request, Guid buId)
        {
            var enterprises = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Select(t => new LocationMinimumTreeNodeWithEndorserViewModel()
                {
                    Id = t.Id,
                    Name = t.Name,
                    ParentId = t.EnterpriseParentId
                }).ToListAsync();

            var buChildrenEnterprises = EnterpriseLocationHelper.GetLowerEnterpriseIds(enterprises, buId);

            var allLocations = await unitOfWork.MDLocationRepository.GetQuery(request.IncludeInactive)
                .Where(t => buChildrenEnterprises.Contains(t.MDEnterpriseId) || t.MDEnterpriseId == buId)
                .Select(m => new LocationMinimumTreeNodeWithEndorserViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    ParentId = m.LocationParentId,
                    MDEnterpriseId = m.MDEnterpriseId,
                }).ToListAsync();

            var result = allLocations.Where(m => m.MDEnterpriseId == buId && !m.ParentId.HasValue)
                .Select(r => new LocationMinimumTreeNodeWithEndorserViewModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    ParentId = Guid.Empty,
                })
                .FirstOrDefault();

            result.Children = new List<LocationMinimumTreeNodeWithEndorserViewModel>();
            foreach (var enterprise in buChildrenEnterprises)
            {
                var enterpriseLocations = allLocations.Where(t => t.MDEnterpriseId == enterprise).ToList();
                var locationTree = GetLocationTree(enterpriseLocations);
                if (locationTree != null)
                {
                    result.Children.Add(locationTree);
                }
            }

            return result;
        }

        public class LocationSqlResult
        {
            public Guid Id { get; set; }

            public string Name { get; set; }

            public Guid? LocationParentId { get; set; }

            public Guid MDEnterpriseId { get; set; }

            public string DisplayName { get; set; }

            public Guid? UserId { get; set; }

            public string RoleName { get; set; }
        }
    }
}
