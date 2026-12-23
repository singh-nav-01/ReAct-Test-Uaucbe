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
    public class SearchMdLocationByEnterpriseForUaucHandler : BaseHandler, ICommandHandler<GetLocationTreeByEnterpriseForUaucCommand, TreeNodeViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;
        public SearchMdLocationByEnterpriseForUaucHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<TreeNodeViewModel> ExecuteAsync(GetLocationTreeByEnterpriseForUaucCommand request)
        {
            var enterpriseId = request.EnterpriseId.HasValue ? request.EnterpriseId.Value
                : _signInManager.ListSelectedOpuIds.FirstOrDefault();

            bool isGetLocationForBU = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .AnyAsync(t => t.Id == enterpriseId && t.EnterpriseType.Name == Constant.EnterpriseType.BusinessUnit);

            if (isGetLocationForBU)
            {
                return await GetLocationForBU(request, enterpriseId);
            }

            var query = unitOfWork.MDLocationRepository.GetQuery(request.IncludeInactive).Where(t => t.MDEnterpriseId == enterpriseId && t.IsHideForUAUC != true);

            if (!string.IsNullOrEmpty(request.Type))
            {
                query = query.Where(t => t.LocationType.Name == request.Type);
            }

            var lstLocations = await query
                           .Select(m => new LocationTreeNodeViewModel
                           {
                               Id = m.Id,
                               Name = m.Name,
                               ParentId = m.LocationParentId,
                               Order = m.Order,
                               IsRequirePerformanceReport = m.IsPerformanceReportRequired.HasValue ? m.IsPerformanceReportRequired.Value : false,
                           })
                           .ToListAsync();

            return await GetLocationTree(lstLocations);
        }

        private async Task<TreeNodeViewModel> GetLocationTree(List<LocationTreeNodeViewModel> lstLocations)
        {
            TreeNodeViewModel result = new TreeNodeViewModel();

            result = lstLocations
               .Where(m => m.ParentId == null) //m.LocationType == Constant.LocationTree.Root
               .Select(r => new TreeNodeViewModel
               {
                   Id = r.Id,
                   Name = r.Name,
                   ParentId = Guid.Empty,
                   IsRequirePerformanceReport = r.IsRequirePerformanceReport,
               })
               .FirstOrDefault();


            if (result != null)
            {
                result.Children = await GetChildLocation(lstLocations, result);
            }

            return result;
        }

        private async Task<List<TreeNodeViewModel>> GetChildLocation(List<LocationTreeNodeViewModel> lstLocations,
            TreeNodeViewModel parentNode)
        {
            var lstChild = lstLocations
                .Where(l => l.ParentId == parentNode.Id)
                .OrderBy(m => m.Order)
                .ThenBy(m => m.Name)
                .Select(r => new TreeNodeViewModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    ParentId = parentNode.Id,
                    IsRequirePerformanceReport = r.IsRequirePerformanceReport
                })
                .ToList();

            if (lstChild.Any())
            {
                parentNode.Children = lstChild;
                foreach (var child in lstChild)
                {
                    await GetChildLocation(lstLocations, child);
                }
            }

            return lstChild;

        }

        private async Task<TreeNodeViewModel> GetLocationForBU(GetLocationTreeByEnterpriseForUaucCommand request, Guid buId)
        {
            var enterprises = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Select(t => new TreeNodeViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    ParentId = t.EnterpriseParentId
                }).ToListAsync();

            var buChildrenEnterprises = EnterpriseLocationHelper.GetLowerEnterpriseIds(enterprises, buId);

            var allLocations = await unitOfWork.MDLocationRepository.GetQuery(request.IncludeInactive)
                .Where(t => t.IsHideForUAUC != true && (buChildrenEnterprises.Contains(t.MDEnterpriseId) || t.MDEnterpriseId == buId))
                .Select(m => new LocationTreeNodeViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    ParentId = m.LocationParentId,
                    Order = m.Order,
                    MDEnterpriseId = m.MDEnterpriseId,
                    IsRequirePerformanceReport = m.IsPerformanceReportRequired.HasValue ? m.IsPerformanceReportRequired.Value : false,
                }).ToListAsync();

            TreeNodeViewModel result = allLocations.Where(m => m.MDEnterpriseId == buId && !m.ParentId.HasValue) //m.LocationType == Constant.LocationTree.Root
               .Select(r => new TreeNodeViewModel
               {
                   Id = r.Id,
                   Name = r.Name,
                   ParentId = Guid.Empty,
                   IsRequirePerformanceReport = r.IsRequirePerformanceReport
               })
               .FirstOrDefault();

            result.Children = new List<TreeNodeViewModel>();
            foreach (var enterprise in buChildrenEnterprises)
            {
                var enterpriseLocations = allLocations.Where(t => t.MDEnterpriseId == enterprise).ToList();
                var locationTree = await GetLocationTree(enterpriseLocations);
                if (locationTree != null)
                {
                    result.Children.Add(locationTree);
                }
            }

            return result;
        }
    }
}
