using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetQualityCheckingDonutChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetQualityCheckingDonutChartCommand, List<QualityCheckingChartViewModel>>
    {
        public GetQualityCheckingDonutChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<List<QualityCheckingChartViewModel>> ExecuteAsync(GetQualityCheckingDonutChartCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var result = new List<QualityCheckingChartViewModel>();

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto
                {
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,
                    PoorQuality = d.Analytic.PoorQuality,

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                    IsStaff = d.IsStaff,
                    LocationId = d.LocationId,
                    OpuId = d.MDEnterpriseId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,
                    AiscObservationSource = d.AiscObservationSource,
                    IsNearMiss = d.IsNearMiss,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                });

            query = query.Where(d => d.IsNearMiss == false);
            query = query.Where(d => d.PoorQuality != null);
            query = this.ApplyFilter(query, request);

            #region filter by tab name

            switch (request.TabName)
            {
                case Constant.UAUCInsight.TabName.CORPORATION:
                    var buItems = unitOfWork.MDEnterpriseRepository.GetQuery(x => x.Name == Constant.EnterpriseType.BusinessUnit)
                        .Select(e => new
                        {
                            e.Id,
                            e.Name
                        })
                        .OrderBy(d => d.Name)
                        .ToList();

                    var grpBUDataItems = query.GroupBy(x => new { x.BuId, x.PoorQuality })
                        .Select(grp => new
                        {
                            Total = grp.Count(),
                            BuId = grp.Key.BuId,
                            grp.Key.PoorQuality
                        }).ToList();

                    foreach (var item in buItems)
                    {
                        var data = new QualityCheckingChartViewModel()
                        {
                            BuId = item.Id,
                            Title = item.Name,
                            Total = grpBUDataItems.Where(d => d.BuId == item.Id).Sum(x => x.Total),
                            Data = new List<BaseChartViewModel>
                            {
                                new BaseChartViewModel
                                {
                                    Name = Constant.UAUCInsight.QualityCheckingType.Poor,
                                    Value = grpBUDataItems.Where(d => d.BuId == item.Id && d.PoorQuality == true).Sum(x => x.Total),
                                    Color = Constant.UAUCInsight.QualityCheckingColor.Poor
                                },
                                new BaseChartViewModel
                                {
                                    Name = Constant.UAUCInsight.QualityCheckingType.Good,
                                    Value = grpBUDataItems.Where(d => d.BuId == item.Id && d.PoorQuality == false).Sum(x => x.Total),
                                    Color = request.IsMisc ? Constant.UAUCInsight.QualityCheckingColor.GoodMisc : Constant.UAUCInsight.QualityCheckingColor.Good
                                }
                            }
                        };

                        result.Add(data);
                    }
                    break;
                case Constant.UAUCInsight.TabName.BU:
                    if (request.BuId == null) return result;

                    var opuItems = unitOfWork.MDEnterpriseRepository.GetQuery(d => d.EnterpriseType.Name == Constant.EnterpriseType.OPU &&
                        (d.EnterpriseParent.EnterpriseParentId == request.BuId || d.EnterpriseParent.EnterpriseParent.EnterpriseParentId == request.BuId))
                        .Select(d => new
                        {
                            d.Id,
                            d.Name
                        })
                        .OrderBy(d => d.Name)
                        .ToList();

                    query = query.Where(d => d.OpuId != null);
                    var grpOPUDataItems = query.GroupBy(d => new { d.OpuId, d.PoorQuality })
                        .Select(grp => new
                        {
                            Total = grp.Count(),
                            grp.Key.OpuId,
                            grp.Key.PoorQuality
                        }).ToList();


                    foreach (var opuItem in opuItems)
                    {
                        var opuChartModel = new QualityCheckingChartViewModel()
                        {
                            OpuId = opuItem.Id,
                            Title = opuItem.Name,
                            Total = grpOPUDataItems.Where(d => d.OpuId == opuItem.Id).Sum(x => x.Total),
                            Data = new List<BaseChartViewModel>
                            {
                                 new BaseChartViewModel
                                 {
                                    Name = Constant.UAUCInsight.QualityCheckingType.Poor,
                                    Value = grpOPUDataItems.Where(d => d.OpuId == opuItem.Id && d.PoorQuality == true).Sum(x => x.Total),
                                    Color = Constant.UAUCInsight.QualityCheckingColor.Poor
                                 },
                                  new BaseChartViewModel
                                 {
                                    Name = Constant.UAUCInsight.QualityCheckingType.Good,
                                    Value = grpOPUDataItems.Where(d => d.OpuId == opuItem.Id && d.PoorQuality == false).Sum(x => x.Total),
                                    Color = request.IsMisc ? Constant.UAUCInsight.QualityCheckingColor.GoodMisc : Constant.UAUCInsight.QualityCheckingColor.Good
                                 }
                            }
                        };

                        result.Add(opuChartModel);
                    }
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    if (request.ChildOrgs.Any())
                    {
                        var grpOpuDataItems = query.GroupBy(d => new { d.PoorQuality, OpuId = d.OpuId })
                            .Select(grp => new
                            {
                                PoorQuality = grp.Key.PoorQuality,
                                OpuId = grp.Key.OpuId,
                                Total = grp.Count(),
                            })
                            .ToList();
                        foreach (var child in request.ChildOrgs)
                        {
                            var opuChartModel = new QualityCheckingChartViewModel()
                            {
                                ChildLocationId = child.Id,
                                ChildLocationLeafIds = child.LeafOpuIds,
                                Title = child.Name,
                                Total = grpOpuDataItems.Where(d => d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId)).Sum(x => x.Total),
                                Data = new List<BaseChartViewModel>
                                {
                                    new BaseChartViewModel
                                    {
                                        Name = Constant.UAUCInsight.QualityCheckingType.Poor,
                                        Value = grpOpuDataItems.Where(d => (d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId)) && d.PoorQuality == true).Sum(x => x.Total),
                                        Color = Constant.UAUCInsight.QualityCheckingColor.Poor
                                    },
                                    new BaseChartViewModel
                                    {
                                        Name = Constant.UAUCInsight.QualityCheckingType.Good,
                                        Value = grpOpuDataItems.Where(d => (d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId)) && d.PoorQuality == false).Sum(x => x.Total),
                                        Color = request.IsMisc ? Constant.UAUCInsight.QualityCheckingColor.GoodMisc : Constant.UAUCInsight.QualityCheckingColor.Good
                                    }
                                }
                            };

                            result.Add(opuChartModel);
                        }
                    }
                    else if (request.ChildLocations.Any() || request.CurrentLocation != null)
                    {
                        // Group filter by Location
                        query = query.Where(d => d.LocationId != null);
                        var grpLocationDataItems = query.GroupBy(d => new { d.PoorQuality, LocationId = d.LocationId.Value })
                            .Select(grp => new
                            {
                                PoorQuality = grp.Key.PoorQuality,
                                LocationId = grp.Key.LocationId,
                                Total = grp.Count(),
                            })
                            .ToList();

                        var lstLocationValue = new List<PotentialIncidentByLevelViewModel>();
                        if (request.ChildLocations.Any())
                        {
                            foreach (var childLocation in request.ChildLocations)
                            {
                                var opuChartModel = new QualityCheckingChartViewModel()
                                {
                                    ChildLocationId = childLocation.Id,
                                    ChildLocationLeafIds = childLocation.LeafLocationIds,
                                    Title = childLocation.Name,
                                    Total = grpLocationDataItems.Where(d => d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId)).Sum(x => x.Total),
                                    Data = new List<BaseChartViewModel>
                                    {
                                        new BaseChartViewModel
                                        {
                                            Name = Constant.UAUCInsight.QualityCheckingType.Poor,
                                            Value = grpLocationDataItems.Where(d => (d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId)) && d.PoorQuality == true).Sum(x => x.Total),
                                            Color = Constant.UAUCInsight.QualityCheckingColor.Poor
                                        },
                                        new BaseChartViewModel
                                        {
                                            Name = Constant.UAUCInsight.QualityCheckingType.Good,
                                            Value = grpLocationDataItems.Where(d => (d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId)) && d.PoorQuality == false).Sum(x => x.Total),
                                            Color = request.IsMisc ? Constant.UAUCInsight.QualityCheckingColor.GoodMisc : Constant.UAUCInsight.QualityCheckingColor.Good
                                        }
                                    }
                                };

                                result.Add(opuChartModel);
                            }
                        }
                        else if (request.CurrentLocation != null)
                        {
                            var opuChartModel = new QualityCheckingChartViewModel()
                            {
                                ChildLocationId = request.LocationId,
                                Title = request.CurrentLocation.Name,
                                Total = grpLocationDataItems.Where(d => d.LocationId == request.LocationId).Sum(x => x.Total),
                                Data = new List<BaseChartViewModel>
                                {
                                    new BaseChartViewModel
                                    {
                                        Name = Constant.UAUCInsight.QualityCheckingType.Poor,
                                        Value = grpLocationDataItems.Where(d => d.LocationId == request.LocationId && d.PoorQuality == true).Sum(x => x.Total),
                                        Color = Constant.UAUCInsight.QualityCheckingColor.Poor
                                    },
                                    new BaseChartViewModel
                                    {
                                        Name = Constant.UAUCInsight.QualityCheckingType.Good,
                                        Value = grpLocationDataItems.Where(d => d.LocationId == request.LocationId && d.PoorQuality == false).Sum(x => x.Total),
                                        Color = Constant.UAUCInsight.QualityCheckingColor.Good
                                    }
                                }
                            };

                            result.Add(opuChartModel);
                        }
                    }
                    break;
            }

            #endregion

            result = result.Where(x => x.Total > 0).ToList();

            #region fake data
            //var dataf = new List<BaseChartViewModel>{
            //                    new BaseChartViewModel
            //                     {
            //                        Name = "Poor",
            //                        Value =11,
            //                        Color = "#EE8886"
            //                     },
            //                    new BaseChartViewModel
            //                     {
            //                        Name = "Good",
            //                        Value = 55,
            //                        Color = "#00A19C"
            //                     }
            //};

            //var fakeData = new List<QualityCheckingChartViewModel>
            //{
            //    new QualityCheckingChartViewModel{ChartId = "donut_details_chart_quality_checking1",Title = "Malaysia Petroleum Management",Total = 66,Data=dataf },
            //    new QualityCheckingChartViewModel{ChartId = "donut_details_chart_quality_checking2",Title = "Business Units",Total = 18,Data=dataf},
            //    new QualityCheckingChartViewModel{ChartId = "donut_details_chart_quality_checking3",Title = "Development & Production",Total = 32,Data=dataf},
            //    new QualityCheckingChartViewModel{ChartId = "donut_details_chart_quality_checking4",Title = "PD&T",Total = 16,Data=dataf}
            //};

            #endregion

            return result;
        }
    }
}
