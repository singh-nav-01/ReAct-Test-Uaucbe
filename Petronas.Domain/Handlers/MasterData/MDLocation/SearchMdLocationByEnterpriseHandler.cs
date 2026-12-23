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
    public class SearchMdLocationByEnterpriseHandler : BaseHandler,
        ICommandHandler<GetLocationTreeByEnterpriseCommand, LocationMinimumTreeNodeViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;

        public SearchMdLocationByEnterpriseHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<LocationMinimumTreeNodeViewModel> ExecuteAsync(GetLocationTreeByEnterpriseCommand request)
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

            //Insert root location
            if (!query.Any())
            {
                var opuInfor = await unitOfWork.MDEnterpriseRepository.GetQuery(t => t.Id == enterpriseId).Select(t =>
                    new
                    {
                        t.Name,
                        t.AcronymName,
                        t.Description,
                        EnterpriseType = t.EnterpriseType.Name
                    }).FirstOrDefaultAsync();

                if (opuInfor != null && opuInfor.EnterpriseType == Constant.EnterpriseType.OPU)
                {
                    var locationTypeId = await unitOfWork.MDLocationTypeRepository
                        .GetQuery(t => t.Name == Constant.LocationType.Root).Select(t => t.Id).FirstOrDefaultAsync();
                    var rootLocation = new Petronas.Model.Entities.MDLocation
                    {
                        Name = opuInfor.Name,
                        AcronymName = opuInfor.AcronymName,
                        Description = opuInfor.Description,
                        MDEnterpriseId = enterpriseId,
                        IsActive = true,
                        LocationTypeId = locationTypeId,
                    };
                    unitOfWork.MDLocationRepository.Add(rootLocation);
                    await unitOfWork.SaveChangesAsync();
                }
            }

            if (!request.IncludeLocationHome)
            {
                query = query.Where(t => t.Name != "Home");
            }

            if (request.IsFilterForUauc)
            {
                query = query.Where(t => t.IsHideForUAUC != true);
            }

            //to load from cache 

            //var enterprise = unitOfWork.MDEnterpriseRepository.GetById(enterpriseId);
            //var cache = MemoryCache.Default;

            //if (enterprise != null && enterprise.Name == "PDB")
            //{
            //    var cacheKey = request.IsFilterForUauc
            //        ? string.Format("cacheUaucLocation_{0}", enterprise.Name)
            //        : string.Format("cacheSearchLocation_{0}", enterprise.Name);
            //     var cacheResult =
            //        cache[cacheKey] as CacheLocationModel;
            //    if (query.Any() && cacheResult != null &&
            //        cacheResult.LastUpdatedAt == query.Max(t => t.UpdatedAt))
            //    {
            //        return cacheResult.Result;
            //    }
            //}


            if (!string.IsNullOrEmpty(request.Type))
            {
                query = query.Where(t => t.LocationType.Name == request.Type);
            }

            var lstLocations = await query.OrderBy(t => t.Order).ThenBy(t => t.Name)
                .Select(m => new LocationMinimumTreeNodeViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    ParentId = m.LocationParentId,
                    IsProcessArea = m.IsProcessArea,
                    LocationTypeName = m.LocationType.Name,
                    IsSelectedBatchUpload = false,
                    IsSelectedUAUCForm = false
                })
                .ToListAsync();

            //if (enterprise != null && enterprise.Name == "PDB")
            //{
            //    var cacheKey = request.IsFilterForUauc
            //        ? string.Format("cacheUaucLocation_{0}", enterprise.Name)
            //        : string.Format("cacheSearchLocation_{0}", enterprise.Name);
            //    cache.Set(cacheKey,
            //        new CacheLocationModel()
            //        {
            //            LastUpdatedAt = query.Any() ? query.Max(t => t.UpdatedAt) : DateTime.MinValue,
            //            Result = GetLocationTree(lstLocations)
            //        },
            //        DateTimeOffset.Now.AddDays(30));
            //}

            return GetLocationTree(lstLocations);
        }

        private LocationMinimumTreeNodeViewModel GetLocationTree(List<LocationMinimumTreeNodeViewModel> lstLocations)
        {
            var result = lstLocations
                .Where(m => m.ParentId == null) //m.LocationType == Constant.LocationTree.Root
                .Select(r => new LocationMinimumTreeNodeViewModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    ParentId = Guid.Empty,
                    IsProcessArea = r.IsProcessArea,
                    LocationTypeName = r.LocationTypeName,
                })
                .FirstOrDefault();


            if (result != null)
            {
                result.Children = GetChildLocation(lstLocations, result);
            }

            return result;
        }

        private List<LocationMinimumTreeNodeViewModel> GetChildLocation(
            List<LocationMinimumTreeNodeViewModel> lstLocations,
            LocationMinimumTreeNodeViewModel parentNode)
        {
            var lstChild = lstLocations
                .Where(l => l.ParentId == parentNode.Id)
                //.OrderBy(m => m.Order)
                //.ThenBy(m => m.Name)
                .Select(r => new LocationMinimumTreeNodeViewModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    ParentId = parentNode.Id,
                    IsProcessArea = r.IsProcessArea,
                    LocationTypeName = r.LocationTypeName,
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

            foreach (var location in lstChild)
            {
                if (location.Children == null && location.ParentId != Guid.Empty && parentNode.ParentId != Guid.Empty)
                {
                    location.IsSelectedBatchUpload = true;
                    parentNode.IsSelectedBatchUpload = true;
                    location.IsSelectedUAUCForm = true;
                }

                if (location.Children == null && location.ParentId != Guid.Empty && parentNode.ParentId == Guid.Empty)
                {
                    location.IsSelectedBatchUpload = true;
                    location.IsSelectedUAUCForm = true;
                }
            }

            return lstChild;

        }

        private async Task<LocationMinimumTreeNodeViewModel> GetLocationForBu(
            GetLocationTreeByEnterpriseCommand request, Guid buId)
        {
            var enterprises = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Select(t => new LocationMinimumTreeNodeViewModel()
                {
                    Id = t.Id,
                    Name = t.Name,
                    ParentId = t.EnterpriseParentId,
                }).ToListAsync();

            var buChildrenEnterprises = EnterpriseLocationHelper.GetLowerEnterpriseIds(enterprises, buId);

            var location = unitOfWork.MDLocationRepository.GetQuery(request.IncludeInactive);

            if (!request.IncludeLocationHome)
            {
                location = location.Where(t => t.Name != "Home");
            }

            var allLocations = await location
                .Where(t => buChildrenEnterprises.Contains(t.MDEnterpriseId) || t.MDEnterpriseId == buId)
                .Select(m => new LocationMinimumTreeNodeViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    ParentId = m.LocationParentId,
                    MDEnterpriseId = m.MDEnterpriseId,
                    IsProcessArea = m.IsProcessArea,
                    LocationTypeName = m.LocationType.Name
                }).ToListAsync();

            var result = allLocations.Where(m => m.MDEnterpriseId == buId && !m.ParentId.HasValue)
                .Select(r => new LocationMinimumTreeNodeViewModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    ParentId = Guid.Empty,
                    IsProcessArea = r.IsProcessArea,
                    LocationTypeName = r.LocationTypeName
                })
                .FirstOrDefault();

            result.Children = new List<LocationMinimumTreeNodeViewModel>();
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
    }
}
