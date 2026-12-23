using Petronas.Core.Command;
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
    public class SearchMdLocationPdtByEnterpriseHandler : BaseHandler,
        ICommandHandler<GetLocationPdtTreeByEnterpriseCommand, LocationMinimumTreeNodeViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;

        public SearchMdLocationPdtByEnterpriseHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<LocationMinimumTreeNodeViewModel> ExecuteAsync(GetLocationPdtTreeByEnterpriseCommand request)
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

            var lstAllOpuIds = EnterpriseHelper.GetListEnterpriseIdByEnterpriseIdParent(unitOfWork, enterpriseId);

            //bool isGetLocationForBu = await unitOfWork.MDEnterpriseRepository.GetQuery()
            //    .AnyAsync(t => t.Id == enterpriseId && t.EnterpriseType.Name == Constant.EnterpriseType.BusinessUnit);

            //if (isGetLocationForBu)
            //{
            //    //return await GetLocationForBu(request, enterpriseId);
            //}

            var query = unitOfWork.MDLocationRepository.GetQuery(request.IncludeInactive)
                .Where(t => t.MDEnterprisePdtId.HasValue && lstAllOpuIds.Contains(t.MDEnterprisePdtId.Value));

            if (!request.IncludeLocationHome)
            {
                query = query.Where(t => t.Name != "Home");
            }

            if (request.IsFilterForUauc)
            {
                query = query.Where(t => t.IsHideForUAUC != true);
            }

            if (!string.IsNullOrEmpty(request.Type))
            {
                query = query.Where(t => t.LocationType.Name == request.Type);
            }

            var lstOpuIds = query.Select(t => t.MDEnterpriseId).ToList();
            var lstAllLocations = unitOfWork.MDLocationRepository.GetQuery(t => lstOpuIds.Contains(t.MDEnterpriseId))
                .Select(m => new LocationMinimumTreeNodeViewModel()
                {
                    Id = m.Id,
                    Name = m.Name,
                    ParentId = m.LocationParentId,
                }).ToList();

            var rootLocationId = Guid.NewGuid();

            var rootLocation = new LocationMinimumTreeNodeViewModel()
            {
                Name = "PD&T",
                Id = rootLocationId
            };



            var lstLocations = await query
                .Select(m => new LocationMinimumTreeNodeViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    ParentId = m.LocationParentId,
                    MDEnterpriseId = m.MDEnterpriseId,
                    IsSelectedUAUCForm = true,
                })
                .ToListAsync();

            var lstReturnLocations = new List<LocationMinimumTreeNodeViewModel>();

            foreach (var location in lstLocations)
            {
                GetParentLocationId(lstAllLocations, lstReturnLocations, location);
            }

            lstReturnLocations = lstReturnLocations.GroupBy(t => t.Id).Select(t => t.FirstOrDefault()).ToList();
            rootLocation.Children = lstAllLocations.Where(t => !t.ParentId.HasValue).Select(r =>
                new LocationMinimumTreeNodeViewModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    ParentId = rootLocationId,
                    IsProcessArea = r.IsProcessArea,
                    LocationTypeName = r.LocationTypeName,
                }).ToList();

            foreach (var rootChild in rootLocation.Children)
            {
                rootChild.Children = GetChildLocation(lstReturnLocations, rootChild);
            }

            return rootLocation;
        }

        public void GetParentLocationId(List<LocationMinimumTreeNodeViewModel> allLocations,
            List<LocationMinimumTreeNodeViewModel> lstReturnLocations, LocationMinimumTreeNodeViewModel childLocation)
        {
            lstReturnLocations.Add(childLocation);
            var parent = allLocations.FirstOrDefault(t => t.Id == childLocation.ParentId);
            if (parent != null)
            {
                GetParentLocationId(allLocations, lstReturnLocations, parent);
            }
        }

        //public LocationMinimumTreeNodeViewModel GetLocationTree(List<LocationMinimumTreeNodeViewModel> lstLocations)
        //{
        //    var lstOpuIds = lstLocations.Select(t => t.MDEnterpriseId).ToList();
        //    var lstAllLocations = unitOfWork.MDLocationRepository.GetQuery(t => lstOpuIds.Contains(t.MDEnterpriseId))
        //        .Select(m => new LocationMinimumTreeNodeViewModel()
        //        {
        //            Id = m.Id,
        //            Name = m.Name,
        //            ParentId = m.LocationParentId,
        //        }).ToList();




        //    return null;
        //}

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
    }
}
