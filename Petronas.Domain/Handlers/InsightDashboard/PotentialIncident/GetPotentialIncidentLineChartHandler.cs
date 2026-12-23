using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetPotentialIncidentLineChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetPotentialIncidentLineChartCommand, PotentialIncidentLineChartViewModel>
    {
        public GetPotentialIncidentLineChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<PotentialIncidentLineChartViewModel> ExecuteAsync(GetPotentialIncidentLineChartCommand request)
        {
            await UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                 .Select(d => new UAUCInsightDto()
                 {
                     Status = d.Status,
                     ObservationDateTime = d.ObservationDateTime,

                     IllnessInjury = d.Analytic.IllnessInjury,
                     FireExplosion = d.Analytic.FireExplosion,
                     Lopc = d.Analytic.Lopc,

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

            switch (request.Category)
            {
                case Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury:
                    query = query.Where(x => x.IllnessInjury == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion:
                    query = query.Where(x => x.FireExplosion == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort:
                    query = query.Where(x => x.Lopc == true);
                    break;
            }
            query = this.ApplyFilter(query, request);

            var result = new PotentialIncidentLineChartViewModel();

            switch (request.TabName)
            {
                case Constant.UAUCInsight.TabName.CORPORATION:
                    // Get all Bussines Unit
                    var buItems = unitOfWork.MDEnterpriseRepository.GetQuery(d => d.EnterpriseType.Name == Constant.EnterpriseType.BusinessUnit)
                        .Select(d => new
                        {
                            d.Id,
                            d.Name,
                            d.ColorCode
                        })
                        .OrderBy(d => d.Name)
                        .ToList();

                    query = query.Where(d => d.BuId != null);
                    var grpBUDataItems = query.GroupBy(d => new { d.BuId, d.ObservationDateTime })
                        .Select(grp => new UAUCInsightDateBUGroupDto()
                        {
                            Date = grp.Key.ObservationDateTime,
                            Count = grp.Count(),
                            BuId = grp.Key.BuId,
                        })
                        .ToList();
                    result.Total = grpBUDataItems.Sum(d => d.Count);

                    foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
                    {
                        result.Labels.Add(dt.ToString(Constant.UAUCInsight.DateMonthFormat));
                    }
                    #region Old code - Show node by range
                    //// Binding Labels
                    //this.CaculateTotalByDateRange(request, grpBUDataItems.AsQueryable(), (date, countItems, isShow) =>
                    //{
                    //    result.Labels.Add(date.ToString(Constant.UAUCInsight.DateMonthFormat));
                    //    return "";
                    //});
                    #endregion

                    foreach (var buItem in buItems)
                    {
                        var buChartModel = new PotentialIncidentLineChartModel()
                        {
                            Name = buItem.Name,
                            Color = buItem.ColorCode,
                            EnterpriseId = buItem.Id
                        };

                        foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
                        {
                            var buChartNode = new PotentialIncidentLineChartItem
                            {
                                Date = dt.ToString(Constant.UAUCInsight.DateFormat),
                                Value = grpBUDataItems.Where(d => d.BuId == buItem.Id && d.Date.Value.Date == dt).Sum(d => d.Count)
                            };
                            buChartModel.Data.Add(buChartNode);
                        }
                        #region Old code - Show node by range
                        //CaculateTotalByDateRange(request, grpBUDataItems.AsQueryable(), (date, countItems, isShow) =>
                        //{
                        //    buChartModel.Data.Add(new PotentialIncidentChartItem
                        //    {
                        //        Date = date.ToString(Constant.UAUCInsight.DateFormat),
                        //        Value = countItems
                        //    });
                        //    return "";
                        //}, (d => d.BuId == buItem.Id));
                        #endregion

                        result.Items.Add(buChartModel);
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
                            d.Name,
                            d.ColorCode
                        })
                        .OrderBy(d => d.Name)
                        .ToList();

                    query = query.Where(d => d.OpuId != null);
                    var grpOPUDataItems = query.GroupBy(d => new { d.OpuId, d.ObservationDateTime })
                        .Select(grp => new UAUCInsightDateOpuGroupDto()
                        {
                            Date = grp.Key.ObservationDateTime,
                            OpuId = grp.Key.OpuId,
                            Count = grp.Count(),
                        })
                        .ToList();
                    result.Total = grpOPUDataItems.Sum(d => d.Count);

                    foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
                    {
                        result.Labels.Add(dt.ToString(Constant.UAUCInsight.DateMonthFormat));
                    }
                    #region Old code - Show node by range
                    //// Binding Labels
                    //this.CaculateTotalByDateRange(request, grpOPUDataItems.AsQueryable(), (date, countItems, isShow) =>
                    //{
                    //    result.Labels.Add(date.ToString(Constant.UAUCInsight.DateMonthFormat));
                    //    return "";
                    //});
                    #endregion

                    foreach (var opuItem in opuItems)
                    {
                        var opuChartModel = new PotentialIncidentLineChartModel()
                        {
                            Name = opuItem.Name,
                            Color = opuItem.ColorCode,
                            EnterpriseId = opuItem.Id
                        };

                        foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
                        {
                            var opuChartNode = new PotentialIncidentLineChartItem
                            {
                                Date = dt.ToString(Constant.UAUCInsight.DateFormat),
                                Value = grpOPUDataItems.Where(d => d.OpuId == opuItem.Id && d.Date.Value.Date == dt).Sum(d => d.Count)
                            };
                            opuChartModel.Data.Add(opuChartNode);
                        }
                        #region Old Code - Show by range
                        //CaculateTotalByDateRange(request, grpOPUDataItems.AsQueryable(), (date, countItems, isShow) =>
                        //{
                        //    opuChartModel.Data.Add(new PotentialIncidentChartItem
                        //    {
                        //        Date = date.ToString(Constant.UAUCInsight.DateFormat),
                        //        Value = countItems
                        //    });
                        //    return "";
                        //}, (d => d.OpuId == opuItem.Id));
                        #endregion

                        result.Items.Add(opuChartModel);
                    }

                    // Only show 4 Items
                    var hiddentItems = result.Items.OrderByDescending(d => d.Total).ThenBy(d => d.Name).Skip(4).ToList();
                    hiddentItems.ForEach(d => d.IsShow = false);
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
                    {
                        result.Labels.Add(dt.ToString(Constant.UAUCInsight.DateMonthFormat));
                    }

                    if (request.ChildOrgs.Any())
                    {
                        // Group filter by Opu
                        var grpOpuDataItems = query.GroupBy(d => new { d.ObservationDateTime, d.OpuId })
                            .Select(grp => new
                            {
                                Date = grp.Key.ObservationDateTime,
                                OpuId = grp.Key.OpuId,
                                Count = grp.Count(),
                            })
                            .ToList();

                        result.Total = grpOpuDataItems.Sum(d => d.Count);

                        foreach (var child in request.ChildOrgs)
                        {
                            var opuChartModel = new PotentialIncidentLineChartModel()
                            {
                                Name = child.Name,
                                Color = child.ColorCode,
                                EnterpriseId = child.Id
                            };

                            foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
                            {
                                var opuChartNode = new PotentialIncidentLineChartItem
                                {
                                    Date = dt.ToString(Constant.UAUCInsight.DateFormat),
                                    Value = grpOpuDataItems.Where(d => (d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId)) && d.Date.Value.Date == dt).Sum(d => d.Count)
                                };
                                opuChartModel.Data.Add(opuChartNode);
                            }

                            result.Items.Add(opuChartModel);
                        }
                    }
                    else if (request.ChildLocations.Any() || request.CurrentLocation != null)
                    {
                        // Group filter by Location
                        query = query.Where(d => d.LocationId != null);
                        var grpLocationDataItems = query.GroupBy(d => new { d.ObservationDateTime, LocationId = d.LocationId.Value })
                            .Select(grp => new
                            {
                                Date = grp.Key.ObservationDateTime,
                                LocationId = grp.Key.LocationId,
                                Count = grp.Count(),
                            })
                            .ToList();

                        result.Total = grpLocationDataItems.Sum(d => d.Count);
                        if (request.ChildLocations.Any())
                        {
                            foreach (var childLocation in request.ChildLocations)
                            {
                                var opuChartModel = new PotentialIncidentLineChartModel()
                                {
                                    Name = childLocation.Name,
                                    Color = childLocation.ColorCode,
                                    EnterpriseId = childLocation.Id
                                };

                                foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
                                {
                                    var opuChartNode = new PotentialIncidentLineChartItem
                                    {
                                        Date = dt.ToString(Constant.UAUCInsight.DateFormat),
                                        Value = grpLocationDataItems.Where(d => (d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId)) && d.Date.Value.Date == dt).Sum(d => d.Count)
                                    };
                                    opuChartModel.Data.Add(opuChartNode);
                                }

                                result.Items.Add(opuChartModel);
                            }
                        }
                        else if (request.CurrentLocation != null)
                        {
                            var opuChartModel = new PotentialIncidentLineChartModel()
                            {
                                Name = request.CurrentLocation.Name,
                                Color = request.CurrentLocation.ColorCode,
                                EnterpriseId = request.CurrentLocation.Id
                            };

                            foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
                            {
                                var opuChartNode = new PotentialIncidentLineChartItem
                                {
                                    Date = dt.ToString(Constant.UAUCInsight.DateFormat),
                                    Value = grpLocationDataItems.Where(d => d.LocationId == request.LocationId && d.Date.Value.Date == dt).Sum(d => d.Count)
                                };
                                opuChartModel.Data.Add(opuChartNode);
                            }

                            result.Items.Add(opuChartModel);
                        }
                    }

                    // Only show 4 Items
                    var hiddentLocationItems = result.Items.OrderByDescending(d => d.Total).ThenBy(d => d.Name).Skip(4).ToList();
                    hiddentLocationItems.ForEach(d => d.IsShow = false);
                    break;
                default:
                    break;
            }

            #region fake data

            //var random = new Random();

            //var min = 30;
            //var max = 250;

            //var result = new List<PotentialIncidentChartViewModel>
            //{
            //    new PotentialIncidentChartViewModel
            //    {
            //        Name = "Downstream",
            //        Data = new List<PotentialIncidentChartItem>
            //        {
            //            new PotentialIncidentChartItem { Value = random.Next(min, max), Date = DateTime.Now.ToString("MMM dd")},
            //            new PotentialIncidentChartItem { Value = random.Next(min, max), Date = DateTime.Now.ToString("MMM dd")},
            //            new PotentialIncidentChartItem { Value = random.Next(min, max), Date = DateTime.Now.ToString("MMM dd")},
            //            new PotentialIncidentChartItem { Value = random.Next(min, max), Date = DateTime.Now.ToString("MMM dd")},
            //            new PotentialIncidentChartItem { Value = random.Next(min, max), Date = DateTime.Now.ToString("MMM dd")},
            //        },
            //        Color = "#00A49D"
            //    },
            //    new PotentialIncidentChartViewModel
            //    {
            //        Name = "Upstream",
            //        Data = new List<PotentialIncidentChartItem>
            //        {
            //            new PotentialIncidentChartItem { Value = random.Next(min, max), Date = DateTime.Now.ToString("MMM dd")},
            //            new PotentialIncidentChartItem { Value = random.Next(min, max), Date = DateTime.Now.ToString("MMM dd")},
            //            new PotentialIncidentChartItem { Value = random.Next(min, max), Date = DateTime.Now.ToString("MMM dd")},
            //            new PotentialIncidentChartItem { Value = random.Next(min, max), Date = DateTime.Now.ToString("MMM dd")},
            //            new PotentialIncidentChartItem { Value = random.Next(min, max), Date = DateTime.Now.ToString("MMM dd")},
            //        },
            //        Color = "#9AD8D2"
            //    },
            //    new PotentialIncidentChartViewModel
            //    {
            //        Name = "New Gas and Energy",
            //        Data = new List<PotentialIncidentChartItem>
            //        {
            //            new PotentialIncidentChartItem { Value = random.Next(min, max), Date = DateTime.Now.ToString("MMM dd")},
            //            new PotentialIncidentChartItem { Value = random.Next(min, max), Date = DateTime.Now.ToString("MMM dd")},
            //            new PotentialIncidentChartItem { Value = random.Next(min, max), Date = DateTime.Now.ToString("MMM dd")},
            //            new PotentialIncidentChartItem { Value = random.Next(min, max), Date = DateTime.Now.ToString("MMM dd")},
            //            new PotentialIncidentChartItem { Value = random.Next(min, max), Date = DateTime.Now.ToString("MMM dd")},
            //        },
            //        Color = "#58478D"
            //    },
            //    new PotentialIncidentChartViewModel
            //    {
            //        Name = "Other",
            //        Data = new List<PotentialIncidentChartItem>
            //        {
            //            new PotentialIncidentChartItem { Value = random.Next(min, max), Date = DateTime.Now.ToString("MMM dd")},
            //            new PotentialIncidentChartItem { Value = random.Next(min, max), Date = DateTime.Now.ToString("MMM dd")},
            //            new PotentialIncidentChartItem { Value = random.Next(min, max), Date = DateTime.Now.ToString("MMM dd")},
            //            new PotentialIncidentChartItem { Value = random.Next(min, max), Date = DateTime.Now.ToString("MMM dd")},
            //            new PotentialIncidentChartItem { Value = random.Next(min, max), Date = DateTime.Now.ToString("MMM dd")},
            //        },
            //        Color = "#AEAAB8"
            //    }
            //};

            #endregion

            return result;
        }
    }
}
