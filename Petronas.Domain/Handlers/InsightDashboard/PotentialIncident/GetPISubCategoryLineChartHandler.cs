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
    public class GetPISubCategoryLineChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetPISubCategoryLineChartCommand, PISubCategoryLineChartViewModel>
    {
        public GetPISubCategoryLineChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<PISubCategoryLineChartViewModel> ExecuteAsync(GetPISubCategoryLineChartCommand request)
        {
            await UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                 .Select(d => new UAUCInsightDto()
                 {
                     LopcCategory = d.UAUCAnalyticSubcategory.LopcCategory,
                     FireCategory = d.UAUCAnalyticSubcategory.FireCategory,
                     FireCauses = d.UAUCAnalyticSubcategory.FireCauses,
                     LopcSubcategories = d.UAUCAnalyticSubcategory.LopcSubcategories,

                     FireExplosion = d.Analytic.FireExplosion,
                     Lopc = d.Analytic.Lopc,
                     IllnessInjury = d.Analytic.IllnessInjury,

                     Status = d.Status,
                     ObservationDateTime = d.ObservationDateTime,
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
            switch (request.PotentialIncidentCategory)
            {
                case Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion:
                    query = query.Where(d => d.FireExplosion == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort:
                    query = query.Where(d => d.Lopc == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury:
                    query = query.Where(d => d.IllnessInjury == true);
                    break;
                default:
                    break;
            }

            if (request.OrganizationId != null)
            {
                switch (request.TabName)
                {
                    case Constant.UAUCInsight.TabName.CORPORATION:
                        query = query.Where(d => d.BuId == request.OrganizationId);
                        break;
                    case Constant.UAUCInsight.TabName.BU:
                        query = query.Where(d => d.OpuId == request.OrganizationId);
                        break;
                    case Constant.UAUCInsight.TabName.OPU:
                        var leafLocationIds = request.ChildLocations.Where(x => x.Id == request.OrganizationId).SelectMany(x => x.LeafLocationIds);
                        if (leafLocationIds.Any())
                            query = query.Where(d => d.LocationId == request.OrganizationId || leafLocationIds.Contains(d.LocationId.Value));
                        else
                            query = query.Where(d => d.LocationId == request.OrganizationId);
                        break;
                }
            }

            switch (request.TabName)
            {
                case Constant.UAUCInsight.TabName.CORPORATION:
                    break;
                case Constant.UAUCInsight.TabName.BU:
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    if (request.ChildLocationId != null)
                    {
                        var leafLocationIds = request.ChildLocations.Where(x => x.Id == request.ChildLocationId).SelectMany(x => x.LeafLocationIds);
                        if (leafLocationIds.Any())
                            query = query.Where(d => d.LocationId == request.ChildLocationId || leafLocationIds.Contains(d.LocationId.Value));
                        else
                            query = query.Where(d => d.LocationId == request.ChildLocationId);
                    }
                    break;
            }

            query = this.ApplyFilter(query, request);
            var result = new PISubCategoryLineChartViewModel();

            switch (request.Category)
            {
                case Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion:
                    query = query.Where(x => x.FireExplosion == true);
                    var grpOfFireExplosionDataItems = query.GroupBy(x => new { x.FireCategory, x.ObservationDateTime })
                                   .Select(grp => new
                                   {
                                       SubCategory = !string.IsNullOrEmpty(grp.Key.FireCategory) ? grp.Key.FireCategory : Constant.UAUCInsight.PotentialIncidentSubCategory.Others,
                                       Date = grp.Key.ObservationDateTime,
                                       Total = grp.Count()
                                   })
                                   .ToList();

                    result.Total = grpOfFireExplosionDataItems.Sum(x => x.Total);

                    foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
                    {
                        result.Labels.Add(dt.ToString(Constant.UAUCInsight.DateMonthFormat));
                    }

                    var listCategories = grpOfFireExplosionDataItems.Select(x => x.SubCategory).Distinct().ToList();
                    var lstSubCategoryFireExplosionItem = unitOfWork.PotentialSubCategoryRepository.GetQuery(d => listCategories.Contains(d.Name))
                        .Select(d => new
                        {
                            d.Name,
                            d.ColorCode,
                        })
                        .ToList();

                    foreach (var item in listCategories)
                    {
                        var lineChartCategoryItem = new PISubCategoryLineChartModel()
                        {
                            Name = string.IsNullOrEmpty(item) ? Constant.UAUCInsight.PotentialIncidentSubCategory.Others : item,
                            Color = lstSubCategoryFireExplosionItem.Where(x => x.Name == item).Select(d => d.ColorCode).FirstOrDefault()
                        };

                        foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
                        {
                            var buChartNode = new PISubCategoryLineChartItem
                            {
                                Date = dt.ToString(Constant.UAUCInsight.DateFormat),
                                Value = grpOfFireExplosionDataItems.Where(d => d.SubCategory == item && d.Date.Value.Date == dt).Sum(d => d.Total)
                            };
                            lineChartCategoryItem.Data.Add(buChartNode);
                        }

                        result.Items.Add(lineChartCategoryItem);
                    }
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort:
                    query = query.Where(x => x.Lopc == true);
                    var grpLopcDataItems = query.GroupBy(x => new { x.LopcCategory, x.ObservationDateTime })
                                       .Select(grp => new
                                       {
                                           LopcCategory = grp.Key.LopcCategory,
                                           Date = grp.Key.ObservationDateTime,
                                           Total = grp.Count()
                                       })
                                       .ToList();

                    result.Total = grpLopcDataItems.Sum(x => x.Total);

                    foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
                    {
                        result.Labels.Add(dt.ToString(Constant.UAUCInsight.DateMonthFormat));
                    }

                    #region Slight LOPC
                    var slightLopcItem = new PISubCategoryLineChartModel()
                    {
                        Name = Constant.UAUCInsight.PotentialIncidentSubCategory.SlightLOPC,
                        Color = Constant.UAUCInsight.PotentialIncidentSubCategoryColor.SlightLOPC
                    };

                    foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
                    {
                        var slightLopcChartItem = new PISubCategoryLineChartItem
                        {
                            Date = dt.ToString(Constant.UAUCInsight.DateFormat),
                            Value = grpLopcDataItems.Where(d => d.LopcCategory == Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.AlreadyLOPC && d.Date.Value.Date == dt).Sum(d => d.Total)
                        };
                        slightLopcItem.Data.Add(slightLopcChartItem);
                    }

                    result.Items.Add(slightLopcItem);
                    #endregion

                    #region Potential LOPC
                    var potentialLopcItem = new PISubCategoryLineChartModel()
                    {
                        Name = Constant.UAUCInsight.PotentialIncidentSubCategory.PotentialLOPC,
                        Color = Constant.UAUCInsight.PotentialIncidentSubCategoryColor.PotentialLOPC
                    };

                    foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
                    {
                        var potentialLopcChartItem = new PISubCategoryLineChartItem
                        {
                            Date = dt.ToString(Constant.UAUCInsight.DateFormat),
                            Value = grpLopcDataItems.Where(d => d.LopcCategory == Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.PotentialLOPC && d.Date.Value.Date == dt).Sum(d => d.Total)
                        };
                        potentialLopcItem.Data.Add(potentialLopcChartItem);
                    }

                    result.Items.Add(potentialLopcItem);
                    #endregion

                    #region Others
                    var linechartOthersItem = new PISubCategoryLineChartModel()
                    {
                        Name = Constant.UAUCInsight.PotentialIncidentSubCategory.Others,
                        Color = Constant.UAUCInsight.PotentialIncidentSubCategoryColor.Others
                    };

                    foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
                    {
                        var othersChartItem = new PISubCategoryLineChartItem
                        {
                            Date = dt.ToString(Constant.UAUCInsight.DateFormat),
                            Value = grpLopcDataItems.Where(d => string.IsNullOrEmpty(d.LopcCategory) && d.Date.Value.Date == dt).Sum(d => d.Total)
                        };
                        linechartOthersItem.Data.Add(othersChartItem);
                    }

                    result.Items.Add(linechartOthersItem);
                    #endregion
                    break;
            }

            #region fake data
            //var result = new PISubCategoryLineChartViewModel
            //{
            //    Total = 200,
            //    Labels = new List<string> { "JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC" },
            //    Items = new List<PISubCategoryLineChartModel>()
            //    {
            //        new PISubCategoryLineChartModel
            //        {
            //            Name = "Slight LOPC",
            //            IsShow = true,
            //            Data = new List<PISubCategoryLineChartItem>
            //            {
            //                new PISubCategoryLineChartItem { Value = 90, Date = "Jan 2019"},
            //                new PISubCategoryLineChartItem { Value = 110, Date = "Feb 2019"},
            //                new PISubCategoryLineChartItem { Value = 120, Date = "Mar 2019"},
            //                new PISubCategoryLineChartItem { Value = 50, Date = "May 2019"},
            //                new PISubCategoryLineChartItem { Value = 0, Date = "Jun 2019"},
            //                new PISubCategoryLineChartItem { Value = 0, Date = "Aug 2019"},
            //                new PISubCategoryLineChartItem { Value = 0, Date = "Sep 2019"},
            //                new PISubCategoryLineChartItem { Value = 0, Date = "Oct 2019"},
            //                new PISubCategoryLineChartItem { Value = 0, Date = "Nov 2019"},
            //                new PISubCategoryLineChartItem { Value = 0, Date = "Dec 2019"},
            //            },
            //            Color = "#FFBE4F"
            //        },
            //        new PISubCategoryLineChartModel
            //        {
            //            Name = "Potential LOPC",
            //            IsShow = true,
            //            Data = new List<PISubCategoryLineChartItem>
            //            {
            //                new PISubCategoryLineChartItem { Value = 170, Date = "Jan 2019"},
            //                new PISubCategoryLineChartItem { Value = 160, Date = "Feb 2019"},
            //                new PISubCategoryLineChartItem { Value = 240, Date = "Mar 2019"},
            //                new PISubCategoryLineChartItem { Value = 220, Date = "May 2019"},
            //                new PISubCategoryLineChartItem { Value = 170, Date = "Jun 2019"},
            //                new PISubCategoryLineChartItem { Value = 0, Date = "Aug 2019"},
            //                new PISubCategoryLineChartItem { Value = 0, Date = "Sep 2019"},
            //                new PISubCategoryLineChartItem { Value = 0, Date = "Oct 2019"},
            //                new PISubCategoryLineChartItem { Value = 0, Date = "Nov 2019"},
            //                new PISubCategoryLineChartItem { Value = 0, Date = "Dec 2019"},
            //            },
            //            Color = "#667AD4"
            //        },
            //        new PISubCategoryLineChartModel
            //        {
            //            Name = "Others",
            //            IsShow = true,
            //            Data = new List<PISubCategoryLineChartItem>
            //            {
            //                new PISubCategoryLineChartItem { Value = 125, Date = "Jan 2019"},
            //                new PISubCategoryLineChartItem { Value = 130, Date = "Feb 2019"},
            //                new PISubCategoryLineChartItem { Value = 125, Date = "Mar 2019"},
            //                new PISubCategoryLineChartItem { Value = 150, Date = "May 2019"},
            //                new PISubCategoryLineChartItem { Value = 80, Date = "Jun 2019"},
            //                new PISubCategoryLineChartItem { Value = 60, Date = "Aug 2019"},
            //                new PISubCategoryLineChartItem { Value = 0, Date = "Sep 2019"},
            //                new PISubCategoryLineChartItem { Value = 0, Date = "Oct 2019"},
            //                new PISubCategoryLineChartItem { Value = 0, Date = "Nov 2019"},
            //                new PISubCategoryLineChartItem { Value = 0, Date = "Dec 2019"},
            //            },
            //            Color = "#315D95"
            //        },
            //    }
            //};
            #endregion

            return result;
        }
    }
}
