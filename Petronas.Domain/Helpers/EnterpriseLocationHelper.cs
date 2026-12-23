using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.ViewModel;
using Petronas.Domain.ViewModel.Common;
using Petronas.Domain.ViewModel.MasterData;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Helpers
{
    public class LocationParentIdModel
    {
        public Guid Id { get; set; }
        public Guid? LocationParentId { get; set; }
    }

    public class OpuParentIdModel
    {
        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }
    }
    public static class EnterpriseLocationHelper
    {
        public static async Task<MdLocationViewModel> GetLocationRootOfHigherLevelEnterprise(IPetronasUnitOfWork uow, Guid mdEnterpriseId, string enterpriseType)
        {
            var enterprises = await uow.MDEnterpriseRepository.GetQuery().Select(x => new MDEnterpriseViewModel
            {
                Id = x.Id,
                Name = x.Name,
                AcronymName = x.AcronymName,
                EnterpriseParentId = x.EnterpriseParentId,
                MdEnterpriseType = x.EnterpriseType.Name,
            }).ToListAsync();

            // Find higher level enterprise id 
            var higherLevelEnterpriseId = GetHigherLevelEnterpriseId(enterprises, mdEnterpriseId, enterpriseType);

            var locationRoot = await uow.MDLocationRepository.GetQuery().Where(x =>
                                                      x.MDEnterpriseId == higherLevelEnterpriseId &&
                                                      x.LocationType.Name == Constant.LocationType.Root)
                                            .Select(x => new MdLocationViewModel
                                            {
                                                Id = x.Id,
                                                LocationTypeName = x.LocationType.Name,
                                                Name = x.Name,
                                                AcronymName = x.Name,
                                                Description = x.Description,
                                                MDEnterpriseId = x.MDEnterpriseId,
                                            }).FirstOrDefaultAsync();
            return locationRoot;
        }

        private static Guid GetHigherLevelEnterpriseId(List<MDEnterpriseViewModel> enterprises, Guid mdEnterpriseId, string enterpriseType)
        {
            var enterprise = enterprises.FirstOrDefault(x => x.Id == mdEnterpriseId);

            if (enterprise == null)
                return Guid.Empty;

            if (enterprise.MdEnterpriseType == enterpriseType || !enterprise.EnterpriseParentId.HasValue)
                return enterprise.Id;

            return GetHigherLevelEnterpriseId(enterprises, enterprise.EnterpriseParentId.Value, enterpriseType);
        }

        public static List<TreeNodeViewModel> GetChildEnterpriseForTree(List<TreeNodeViewModel> lstEnterprise,
            TreeNodeViewModel parentNode, bool shouldGetCurrentOpuOnly = false, List<Guid> currentOpuIds = null)
        {
            if (shouldGetCurrentOpuOnly && currentOpuIds != null)
            {
                var lstChild = lstEnterprise
                .Where(l => l.ParentId == parentNode.Id)
                .OrderBy(m => m.Name)
                .Select(r => new TreeNodeViewModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    EnterpriseTypeName = r.EnterpriseTypeName,
                    ParentId = parentNode.Id,
                    IsDisabled = currentOpuIds.Contains(r.Id) ? false : true,
                    ColorCode = r.ColorCode,
                    IsLocation = r.IsLocation,
                    IsPeople = r.IsPeople,
                    IsActivity = r.IsActivity,
                    IsEntity = r.IsEntity,
                    IsDisableEnterprise = r.IsDisableEnterprise,
                })
                .ToList();

                if (lstChild.Any())
                {
                    parentNode.Children = lstChild;

                    foreach (var child in lstChild)
                    {
                        if (child.EnterpriseTypeName == "OPU")
                            child.IsDisableEnterprise = false;

                        GetChildEnterpriseForTree(lstEnterprise, child, shouldGetCurrentOpuOnly, currentOpuIds);
                    }
                }

                return lstChild;
            }
            else
            {
                var lstChild = lstEnterprise
                .Where(l => l.ParentId == parentNode.Id)
                .OrderBy(m => m.Name)
                .Select(r => new TreeNodeViewModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    EnterpriseTypeName = r.EnterpriseTypeName,
                    ParentId = parentNode.Id,
                    IsDisabled = r.IsDisabled,
                    ColorCode = r.ColorCode,
                    IsLocation = r.IsLocation,
                    IsPeople = r.IsPeople,
                    IsActivity = r.IsActivity,
                    IsEntity = r.IsEntity,
                    IsDisableEnterprise = r.IsDisableEnterprise,
                })
                .ToList();

                if (lstChild.Any())
                {
                    parentNode.Children = lstChild;
                    foreach (var child in lstChild)
                    {
                        if (child.EnterpriseTypeName == "OPU")
                            child.IsDisableEnterprise = false;

                        GetChildEnterpriseForTree(lstEnterprise, child);
                    }
                }

                return lstChild;
            }
        }

        public static List<Guid> GetLowerEnterpriseIds(List<TreeNodeViewModel> lstEnterprise, Guid parentId)
        {
            var lstChild = lstEnterprise
                .Where(l => l.ParentId == parentId)
                .OrderBy(m => m.Name)
                .Select(r => r.Id)
                .ToList();

            if (lstChild.Any())
            {
                foreach (var child in lstChild.ToList())
                {
                    lstChild.AddRange(GetLowerEnterpriseIds(lstEnterprise, child));
                }
            }

            return lstChild;
        }

        public static List<Guid> GetLowerEnterpriseIds(List<LocationMinimumTreeNodeViewModel> lstEnterprise, Guid parentId)
        {
            var lstChild = lstEnterprise
                .Where(l => l.ParentId == parentId)
                .OrderBy(m => m.Name)
                .Select(r => r.Id)
                .ToList();

            if (lstChild.Any())
            {
                foreach (var child in lstChild.ToList())
                {
                    lstChild.AddRange(GetLowerEnterpriseIds(lstEnterprise, child));
                }
            }

            return lstChild;
        }

        public static List<Guid> GetLowerEnterpriseIds(List<LocationMinimumTreeNodeWithEndorserViewModel> lstEnterprise, Guid parentId)
        {
            var lstChild = lstEnterprise
                .Where(l => l.ParentId == parentId)
                .OrderBy(m => m.Name)
                .Select(r => r.Id)
                .ToList();

            if (lstChild.Any())
            {
                foreach (var child in lstChild.ToList())
                {
                    lstChild.AddRange(GetLowerEnterpriseIds(lstEnterprise, child));
                }
            }

            return lstChild;
        }

        public static IEnumerable<MdLocationViewModel> GetAllChildLocation(List<MdLocationViewModel> locations, Guid parentLocationId)
        {
            foreach (var location in locations)
            {
                if (location.ParentLocationId == parentLocationId)
                {
                    yield return location;

                    var locationChilds = GetAllChildLocation(locations, location.Id);

                    foreach (var childLocation in locationChilds)
                    {
                        yield return childLocation;
                    }
                }
            }
        }

        public static List<Guid> GetAllChildLocationIds(List<LocationParentIdModel> locations, Guid parentLocationId,
            List<Guid> results)
        {
            if (results == null || !results.Any())
            {
                results = new List<Guid>() { parentLocationId };
            }

            var lstChildLocations = locations.Where(t => t.LocationParentId == parentLocationId);
            foreach (var location in lstChildLocations)
            {
                results.Add(location.Id);
                GetAllChildLocationIds(locations, location.Id, results);

            }

            return results;
        }

        public static List<Guid> GetAllChildOpuIds(List<OpuParentIdModel> opus, Guid parentId,
            List<Guid> results)
        {
            if (results == null || !results.Any())
            {
                results = new List<Guid>() { parentId };
            }

            var lstChilds = opus.Where(t => t.ParentId == parentId);
            foreach (var child in lstChilds)
            {
                results.Add(child.Id);
                GetAllChildOpuIds(opus, child.Id, results);
            }

            return results;
        }

        public static MDEnterprise GetHigherItemByLowerLevelId(IPetronasUnitOfWork unitOfWork, Guid lowerLevelId, string parentType)
        {
            var parentItem = unitOfWork.MDEnterpriseRepository.GetQuery(d => d.Id == lowerLevelId)
                .Select(d => new
                {
                    Enterprise = d.EnterpriseParent,
                    TypeName = d.EnterpriseParent.EnterpriseType.Name
                })
                .FirstOrDefault();

            if (parentItem.Enterprise == null)
                return null;

            if (parentItem.TypeName == parentType)
                return parentItem.Enterprise;

            return GetHigherItemByLowerLevelId(unitOfWork, parentItem.Enterprise.Id, parentType);
        }

        public static Guid? GetHigherIdByLowerLevelId(IPetronasUnitOfWork unitOfWork, Guid lowerLevelId, string parentType)
        {
            var parentItem = unitOfWork.MDEnterpriseRepository.GetQuery(d => d.Id == lowerLevelId)
                .Select(d => new
                {
                    EnterpriseId = d.EnterpriseParentId,
                    TypeName = d.EnterpriseParent.EnterpriseType.Name
                })
                .FirstOrDefault();

            if (parentItem == null || parentItem.EnterpriseId == null)
                return null;

            if (parentItem.TypeName == parentType)
                return parentItem.EnterpriseId;

            return GetHigherIdByLowerLevelId(unitOfWork, parentItem.EnterpriseId.Value, parentType);
        }

        public static List<DashboardTreeNodeViewModel> GetChildEnterpriseForTree(List<DashboardTreeNodeViewModel> lstEnterprise,
            DashboardTreeNodeViewModel parentNode)
        {
            var lstChild = lstEnterprise
                .Where(l => l.ParentId == parentNode.Id)
                .OrderBy(m => m.Name)
                .Select(r => new DashboardTreeNodeViewModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    Order = r.Order,
                    TypeName = r.TypeName,
                    ColorCode = r.ColorCode,
                    ParentId = parentNode.Id,
                    IsLocation = r.IsLocation,
                    IsPeople = r.IsPeople,
                    IsActivity = r.IsActivity,
                    IsEntity = r.IsEntity,
                })
                .ToList();

            if (lstChild.Any())
            {
                parentNode.Children = lstChild;
                foreach (var child in lstChild)
                {
                    GetChildEnterpriseForTree(lstEnterprise, child);
                }
            }

            return lstChild;
        }

        public static List<Guid> GetLowerEnterpriseIds(List<DashboardTreeNodeViewModel> lstEnterprise, Guid parentId)
        {
            var lstChild = lstEnterprise
                .Where(l => l.ParentId == parentId)
                .OrderBy(m => m.Name)
                .Select(r => r.Id)
                .ToList();

            if (lstChild.Any())
            {
                foreach (var child in lstChild.ToList())
                {
                    lstChild.AddRange(GetLowerEnterpriseIds(lstEnterprise, child));
                }
            }

            return lstChild;
        }

        public static void GetLowerLocationIds(List<MDLocation> lstLocation, Guid? parentId, List<Guid> result)
        {
            var lstChild = lstLocation
                .Where(l => parentId.HasValue ? l.LocationParentId == parentId : !l.LocationParentId.HasValue)
                .Select(r => r.Id)
                .ToList();

            if (lstChild.Any())
            {
                foreach (var child in lstChild)
                {
                    result.Add(child);
                    GetLowerLocationIds(lstLocation, child, result);
                }
            }
        }

        public static bool HasRootActiveLocation(IPetronasUnitOfWork unitOfWork, Guid currentLocationId, Guid enterpriseId)
        {
            var locations = unitOfWork.MDLocationRepository.GetQuery().Where(x => x.MDEnterpriseId == enterpriseId).ToList();
            var currentLocation = locations.FirstOrDefault(x => x.Id == currentLocationId);
            if (currentLocation == null) return false;

            var check = CheckRootActiveLocation(currentLocation, locations);
            return check;
        }

        private static bool CheckRootActiveLocation(MDLocation currentLocation, List<MDLocation> locationIds)
        {
            if (currentLocation == null) return false;

            if (!currentLocation.LocationParentId.HasValue)
                return true;

            var parentLoc = locationIds.FirstOrDefault(x => x.Id == currentLocation.LocationParentId);
            return CheckRootActiveLocation(parentLoc, locationIds);
        }
    }
}