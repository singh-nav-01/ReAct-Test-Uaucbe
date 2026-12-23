using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetOrganizationTreeHandler : BaseHandler, ICommandHandler<GetOrganizationTreeCommand, DashboardTreeNodeViewModel>
    {
        public GetOrganizationTreeHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<DashboardTreeNodeViewModel> ExecuteAsync(GetOrganizationTreeCommand request)
        {
            var result = HierarchyHelper.TryGetOrganizationTree();
            if (result != null)
                return result;

            #region 1. Get Tree Enterprise
            var queryEnterprise = unitOfWork.MDEnterpriseRepository.GetQuery();

            var lstEnterprise = await queryEnterprise.Select(m => new DashboardTreeNodeViewModel()
            {
                Id = m.Id,
                Name = m.Name,
                Order = m.Order,
                TypeName = m.EnterpriseType.Name,
                ColorCode = m.ColorCode,
                IsLocation = m.QualityCheckingCriteria != null ? m.QualityCheckingCriteria.IsLocation : false,
                IsPeople = m.QualityCheckingCriteria != null ? m.QualityCheckingCriteria.IsPeople : false,
                IsActivity = m.QualityCheckingCriteria != null ? m.QualityCheckingCriteria.IsActivity : false,
                IsEntity = m.QualityCheckingCriteria != null ? m.QualityCheckingCriteria.IsEntity : false,
                ParentId = m.EnterpriseParentId,
            })
                .ToListAsync();

            result = lstEnterprise.Where(m => m.ParentId == null)
               .Select(r => new DashboardTreeNodeViewModel()
               {
                   Id = r.Id,
                   Name = r.Name,
                   Order = r.Order,
                   TypeName = r.TypeName,
                   ColorCode = r.ColorCode,
                   IsLocation = r.IsLocation,
                   IsPeople = r.IsPeople,
                   IsActivity = r.IsActivity,
                   IsEntity = r.IsEntity,
                   ParentId = Guid.Empty,
               })
               .FirstOrDefault();

            if (result != null)
            {
                result.Children = EnterpriseLocationHelper.GetChildEnterpriseForTree(lstEnterprise, result);
            }
            #endregion

            #region 2. Get all Tree Locations

            var lstLocations = await unitOfWork.MDLocationRepository.GetQuery(d => d.IsHideForUAUC != true)
                .OrderBy(d => d.Order)
                .Select(d => new DashboardTreeNodeViewModel()
                {
                    Id = d.Id,
                    Name = d.Name,
                    Order = d.Order,
                    TypeName = d.LocationType.Name,
                    ColorCode = d.ColorCode,
                    ParentId = d.LocationParentId,
                    OpuId = d.MDEnterpriseId,
                    OpuPdtId = d.MDEnterprisePdtId
                })
                .ToListAsync();

            var lstLocationTreeNode = await GetLocationTree(lstLocations);

            #endregion

            #region 3. Combine Enterprise _ Location to One
            var lstOpu = GetListNodeTypeFromNeastedTreeItem(result, Constant.EnterpriseType.OPU);
            if (lstOpu.Any())
            {
                foreach (var opuItem in lstOpu)
                {
                    var lstLocationUnderOpu = lstLocationTreeNode.FirstOrDefault(d => d.OpuId == opuItem.Id);
                    if (lstLocationUnderOpu != null && lstLocationUnderOpu.Children.Any())
                    {
                        foreach (var child in lstLocationUnderOpu.Children)
                        {
                            child.ParentId = opuItem.Id;
                        }
                        opuItem.LocationId = lstLocationUnderOpu.Id; // Only RootNode get LocationId
                        opuItem.Children = lstLocationUnderOpu.Children;
                    }

                    //var lstLocationPdtUnderOpu = lstLocationTreeNode.Where(d => d.OpuPdtId == opuItem.Id).ToList().Clone();
                    //if (lstLocationPdtUnderOpu.Any())
                    //{
                    //    foreach (var location in lstLocationPdtUnderOpu)
                    //    {
                    //        location.Children = new List<DashboardTreeNodeViewModel>();
                    //    }
                    //    opuItem.Children.AddRange(lstLocationPdtUnderOpu);
                    //}
                }
            }

            #endregion

            #region 4. Try update to Global Cache
            HierarchyHelper.StoreOrganizationTree(result);
            HierarchyHelper.CacheOrganizationTree(result);
            #endregion

            return result;
        }

        #region Private Methods

        private async Task<List<DashboardTreeNodeViewModel>> GetLocationTree(List<DashboardTreeNodeViewModel> lstLocations)
        {
            List<DashboardTreeNodeViewModel> lstParentLocation = lstLocations.Where(m => m.ParentId == null)
               .Select(d => new DashboardTreeNodeViewModel()
               {
                   Id = d.Id,
                   Name = d.Name,
                   Order = d.Order,
                   TypeName = d.TypeName,
                   ParentId = d.ParentId,
                   OpuId = d.OpuId,
                   OpuPdtId = d.OpuPdtId,
               })
               .ToList();
            if (lstParentLocation.Any())
            {
                foreach (var rootNode in lstParentLocation)
                {
                    rootNode.LocationLevel = 0;
                    rootNode.Children = await GetChildLocation(lstLocations, rootNode);
                }
            }

            return lstParentLocation;
        }

        private async Task<List<DashboardTreeNodeViewModel>> GetChildLocation(List<DashboardTreeNodeViewModel> lstLocations,
            DashboardTreeNodeViewModel parentNode)
        {
            var lstChild = lstLocations.Where(l => l.ParentId == parentNode.Id)
                .OrderBy(m => m.Order)
                .ThenBy(m => m.Name)
                .Select(d => new DashboardTreeNodeViewModel()
                {
                    Id = d.Id,
                    Name = d.Name,
                    Order = d.Order,
                    TypeName = d.TypeName,
                    ColorCode = d.ColorCode,
                    ParentId = d.ParentId,
                    OpuId = d.OpuId,
                    OpuPdtId = d.OpuPdtId,
                    LocationLevel = parentNode.LocationLevel + 1,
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

        private List<DashboardTreeNodeViewModel> GetListNodeTypeFromNeastedTreeItem(DashboardTreeNodeViewModel rootNode, string typeName)
        {
            var result = new List<DashboardTreeNodeViewModel>();

            if (rootNode.TypeName == typeName)
                result.Add(rootNode);
            if (rootNode.Children.Any())
            {
                foreach (var childNode in rootNode.Children)
                {
                    var lstChildNode = GetListNodeTypeFromNeastedTreeItem(childNode, typeName);
                    result.AddRange(lstChildNode);
                }
            }

            return result;
        }

        #endregion
    }
}
