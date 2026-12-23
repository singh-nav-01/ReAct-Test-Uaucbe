using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Model;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetTotalManHoursTabHandler : BaseInsightDashboardHandler, ICommandHandler<GetTotalManHoursTabCommand, List<TotalManHoursTabViewModel>>
    {
        public GetTotalManHoursTabHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<List<TotalManHoursTabViewModel>> ExecuteAsync(GetTotalManHoursTabCommand request)
        {
            if (request.SubBuId != null)
            {
                var organizationTreeData = HierarchyHelper.TryGetOrganizationTree();
                if (organizationTreeData != null)
                {
                    var selectedNode = HierarchyHelper.FindCurrentSelectedNode(organizationTreeData, request.SubBuId.Value);
                    if (selectedNode != null)
                    {
                        request.ChildOrgs = selectedNode.Children.Select(x => new OrganizationNodeModel()
                        {
                            Id = x.Id,
                            Name = x.Name,
                            ColorCode = x.ColorCode,
                        })
                            .ToList();
                        foreach (var child in request.ChildOrgs)
                        {
                            var childNode = selectedNode.Children.FirstOrDefault(x => x.Id == child.Id);
                            child.LeafOpuIds = HierarchyHelper.GetOpuLeafIds(childNode, true);
                        }
                    }
                }
            }

            var query = unitOfWork.SummaryManhourRepository.GetQuery()
                .Select(d => new TotalManHoursModel
                {
                    Month = d.Month,
                    Year = d.Year,
                    OpuId = d.OpuId,
                    BuId = d.BuId,
                    TotalUnsafeAct = d.TotalUnsafeAct,
                    TotalUnsafeCondition = d.TotalUnsafeCondition,
                    TotalSafeAct = d.TotalSafeAct,
                    TotalManhour = d.TotalManhour,
                    UaPer1000Manhours = d.UaPer1000Manhours,
                    UcPer1000Manhours = d.UcPer1000Manhours,
                    SaPer1000Manhours = d.SaPer1000Manhours,
                });

            query = query.Where(d => d.Year == DateTime.Now.Year);

            switch (request.HazardClassification)
            {
                case Constant.UAUC.HazardClassification.UnsafeAct:
                    query = query.Where(d => d.TotalUnsafeAct > 0);
                    break;
                case Constant.UAUC.HazardClassification.UnsafeCondition:
                    query = query.Where(d => d.TotalUnsafeCondition > 0);
                    break;
                case Constant.UAUC.HazardClassification.SafeAct:
                    query = query.Where(d => d.TotalSafeAct > 0);
                    break;
                default:
                    break;
            }

            if (request.BuId != null)
            {
                query = query.Where(d => d.BuId == request.BuId);
            }
            if (request.OpuLeafIds.Any())
            {
                query = query.Where(d => request.OpuLeafIds.Contains(d.OpuId.Value));
            }
            if (request.OpuId != null)
            {
                query = query.Where(d => d.OpuId == request.OpuId);
            }
            //if (request.LocationId != null)
            //{
            //    if (request.LocationLeafIds.Any())
            //        query = query.Where(d => d.LocationId == request.LocationId || request.LocationLeafIds.Contains(d.LocationId.Value));
            //    else
            //        query = query.Where(d => d.LocationId == request.LocationId);
            //}

            var result = new List<TotalManHoursTabViewModel>();

            #region Filter by Tab

            switch (request.TabName)
            {
                case Constant.UAUCInsight.TabName.CORPORATION:
                    var buItems = unitOfWork.MDEnterpriseRepository.GetQuery(x => x.EnterpriseType.Name == Constant.EnterpriseType.BusinessUnit)
                        .Select(d => new
                        {
                            d.Id,
                            d.Name
                        }).OrderBy(o => o.Name).ToList();

                    query = query.Where(x => x.BuId != null);
                    var grpItems = query.GroupBy(d => d.BuId)
                        .Select(grp => new
                        {
                            BuId = grp.Key,
                            TotalUnsafeAct = grp.Sum(am => am.TotalUnsafeAct),
                            TotalUnsafeCondition = grp.Sum(am => am.TotalUnsafeCondition),
                            TotalSafeAct = grp.Sum(am => am.TotalSafeAct),
                        }).ToList();

                    foreach (var item in buItems)
                    {
                        var data = new TotalManHoursTabViewModel
                        {
                            BuId = item.Id,
                            Organization = item.Name,
                            Count = grpItems.Where(grp => grp.BuId == item.Id).Sum(x => x.TotalUnsafeAct + x.TotalUnsafeCondition + x.TotalSafeAct)
                        };

                        result.Add(data);
                    }
                    break;
                case Constant.UAUCInsight.TabName.BU:
                    if (request.BuId == null) return result;

                    // Get all OPU
                    var opuItems = unitOfWork.MDEnterpriseRepository.GetQuery(d => d.EnterpriseType.Name == Constant.EnterpriseType.OPU &&
                        (d.EnterpriseParent.EnterpriseParentId == request.BuId || d.EnterpriseParent.EnterpriseParent.EnterpriseParentId == request.BuId))
                        .Select(d => new
                        {
                            d.Id,
                            d.Name
                        }).OrderBy(o => o.Name).ToList();

                    query = query.Where(d => d.OpuId != null);
                    var grpOPUItems = query.GroupBy(d => d.OpuId)
                       .Select(grp => new
                       {
                           OpuId = grp.Key,
                           TotalUnsafeAct = grp.Sum(am => am.TotalUnsafeAct),
                           TotalUnsafeCondition = grp.Sum(am => am.TotalUnsafeCondition),
                           TotalSafeAct = grp.Sum(am => am.TotalSafeAct),
                       }).ToList();

                    foreach (var item in opuItems)
                    {
                        var data = new TotalManHoursTabViewModel
                        {
                            OpuId = item.Id,
                            Organization = item.Name,
                            Count = grpOPUItems.Where(grp => grp.OpuId == item.Id).Sum(x => x.TotalUnsafeAct + x.TotalUnsafeCondition + x.TotalSafeAct)
                        };

                        result.Add(data);
                    }
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    if (!request.ChildOrgs.Any()) return result;
                    foreach (var child in request.ChildOrgs)
                    {
                        // ToDo: QUANGNV8
                    }
                    break;
            }

            #endregion

            result = result.Where(x => x.Count > 0).ToList();

            return result;
        }
    }
}
