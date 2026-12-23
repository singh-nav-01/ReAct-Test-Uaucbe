using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetPotentialIncidentCategoryTablesHandler : BaseInsightDashboardHandler, ICommandHandler<GetPotentialIncidentCategoryTablesCommand, List<CategoryTablePotentialIncidentViewModel>>
    {
        public GetPotentialIncidentCategoryTablesHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<List<CategoryTablePotentialIncidentViewModel>> ExecuteAsync(GetPotentialIncidentCategoryTablesCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,
                    People = d.AnalyticPreprocessing.People,
                    Entity = d.AnalyticPreprocessing.Entity,
                    Issue = d.AnalyticPreprocessing.Issue,
                    SpecLocation = d.AnalyticPreprocessing.SpecLocation,
                    Activity = d.AnalyticPreprocessing.Activity,

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                    IsStaff = d.IsStaff,
                    LocationId = d.LocationId,
                    OpuId = d.MDEnterpriseId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,

                    IllnessInjury = d.Analytic.IllnessInjury,
                    FireExplosion = d.Analytic.FireExplosion,
                    Lopc = d.Analytic.Lopc,

                    FireCategory = d.UAUCAnalyticSubcategory.FireCategory,
                    FireCauses = d.UAUCAnalyticSubcategory.FireCauses,
                    LopcCategory = d.UAUCAnalyticSubcategory.LopcCategory,
                    LopcSubcategories = d.UAUCAnalyticSubcategory.LopcSubcategories,
                    AiscObservationSource = d.AiscObservationSource,
                    IsNearMiss = d.IsNearMiss,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                });

            query = query.Where(d => d.IsNearMiss == false);
            query = this.ApplyFilter(query, request);

            switch (request.Category)
            {
                case Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury:
                    query = query.Where(x => x.IllnessInjury == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion:
                    {
                        query = query.Where(x => x.FireExplosion == true);

                        if (!string.IsNullOrEmpty(request.PotentialIncidentSubCategory))
                        {
                            query = query.Where(x => x.FireCategory == request.PotentialIncidentSubCategory);
                        }
                        switch (request.SubCategory)
                        {
                            case Constant.UAUCInsight.PIFireExplosionSubCategory.FireCategory:
                                query = query.Where(x => x.FireCategory == request.SubCategoryName);
                                break;
                            case Constant.UAUCInsight.PIFireExplosionSubCategory.FireCauses:
                                query = query.Where(x => x.FireCauses == request.SubCategoryName);
                                break;
                        }
                        break;
                    }
                case Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort:
                    {
                        query = query.Where(x => x.Lopc == true);
                        switch (request.PotentialIncidentSubCategory)
                        {
                            case Constant.UAUCInsight.PotentialIncidentSubCategory.SlightLOPC:
                                query = query.Where(x => x.LopcCategory == Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.AlreadyLOPC);
                                break;
                            case Constant.UAUCInsight.PotentialIncidentSubCategory.PotentialLOPC:
                                query = query.Where(x => x.LopcCategory == Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.PotentialLOPC);
                                break;
                            case Constant.UAUCInsight.PotentialIncidentSubCategory.Others:
                                query = query.Where(x => string.IsNullOrEmpty(x.LopcCategory));
                                break;
                        }
                        switch (request.SubCategory)
                        {
                            case Constant.UAUCInsight.PotentialIncidentSubCategory.SlightLOPC:
                                query = query.Where(x => x.LopcCategory == Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.AlreadyLOPC);
                                break;
                            case Constant.UAUCInsight.PotentialIncidentSubCategory.PotentialLOPC:
                                query = query.Where(x => x.LopcCategory == Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.PotentialLOPC);
                                break;
                        }
                        if (!string.IsNullOrEmpty(request.SubCategoryName))
                            query = query.Where(x => x.LopcSubcategories == request.SubCategoryName);
                        break;
                    }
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

            #region Filter by All Category

            query = query.Where(d => (!string.IsNullOrEmpty(d.People) && d.People != "0")
                || (!string.IsNullOrEmpty(d.Entity) && d.Entity != "0")
                || (!string.IsNullOrEmpty(d.Issue) && d.Issue != "0")
                || (!string.IsNullOrEmpty(d.SpecLocation) && d.SpecLocation != "0")
                || (!string.IsNullOrEmpty(d.Activity) && d.Activity != "0"));

            var listAllCategories = query.Select(d => new
            {
                d.People,
                d.Entity,
                d.Issue,
                d.SpecLocation,
                d.Activity,
            })
                .ToList();

            var result = new List<CategoryTablePotentialIncidentViewModel>();
            if (listAllCategories.Any())
            {
                // Issue
                var chartColumnOpuIssue = new CategoryTablePotentialIncidentViewModel()
                {
                    Type = Constant.UAUCInsight.PreprocessingCategory.Issue
                };
                chartColumnOpuIssue.Items = listAllCategories.Where(d => !string.IsNullOrEmpty(d.Issue) && d.Issue != "0")
                    .SelectMany(d => d.Issue.Split(new String[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                    .GroupBy(d => d)
                    .Select(grp => new ColumnViewModel()
                    {
                        Name = grp.Key,
                        Value = grp.Count()
                    })
                    .OrderByDescending(d => d.Value)
                    .Take(request.Limit)
                    .ToList();
                result.Add(chartColumnOpuIssue);

                // Entity
                var chartColumnOpuEntity = new CategoryTablePotentialIncidentViewModel()
                {
                    Type = Constant.UAUCInsight.PreprocessingCategory.Entity
                };
                chartColumnOpuEntity.Items = listAllCategories.Where(d => !string.IsNullOrEmpty(d.Entity) && d.Entity != "0")
                    .SelectMany(d => d.Entity.Split(new String[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                    .GroupBy(d => d)
                    .Select(grp => new ColumnViewModel()
                    {
                        Name = grp.Key,
                        Value = grp.Count()
                    })
                    .OrderByDescending(d => d.Value)
                    .Take(request.Limit)
                    .ToList();
                result.Add(chartColumnOpuEntity);

                // Location
                var chartColumnOpuLocation = new CategoryTablePotentialIncidentViewModel()
                {
                    Type = Constant.UAUCInsight.PreprocessingCategory.SpecLocation
                };
                chartColumnOpuLocation.Items = listAllCategories.Where(d => !string.IsNullOrEmpty(d.SpecLocation) && d.SpecLocation != "0")
                    .SelectMany(d => d.SpecLocation.Split(new String[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                    .GroupBy(d => d)
                    .Select(grp => new ColumnViewModel()
                    {
                        Name = grp.Key,
                        Value = grp.Count()
                    })
                    .OrderByDescending(d => d.Value)
                    .Take(request.Limit)
                    .ToList();
                result.Add(chartColumnOpuLocation);

                // Activity
                var chartColumnOpuActivity = new CategoryTablePotentialIncidentViewModel()
                {
                    Type = Constant.UAUCInsight.PreprocessingCategory.Activity
                };
                chartColumnOpuActivity.Items = listAllCategories.Where(d => !string.IsNullOrEmpty(d.Activity) && d.Activity != "0")
                    .SelectMany(d => d.Activity.Split(new String[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                    .GroupBy(d => d)
                    .Select(grp => new ColumnViewModel()
                    {
                        Name = grp.Key,
                        Value = grp.Count()
                    })
                    .OrderByDescending(d => d.Value)
                    .Take(request.Limit)
                    .ToList();
                result.Add(chartColumnOpuActivity);

                // People
                var chartColumnOpuPeople = new CategoryTablePotentialIncidentViewModel()
                {
                    Type = Constant.UAUCInsight.PreprocessingCategory.People
                };
                chartColumnOpuPeople.Items = listAllCategories.Where(d => !string.IsNullOrEmpty(d.People) && d.People != "0")
                    .SelectMany(d => d.People.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                    .GroupBy(d => d)
                    .Select(grp => new ColumnViewModel()
                    {
                        Name = grp.Key,
                        Value = grp.Count()
                    })
                    .OrderByDescending(d => d.Value)
                    .Take(request.Limit)
                    .ToList();
                result.Add(chartColumnOpuPeople);
            }
            else
            {
                // Issue
                var chartColumnOpuIssue = new CategoryTablePotentialIncidentViewModel()
                {
                    Type = Constant.UAUCInsight.PreprocessingCategory.Issue
                };
                result.Add(chartColumnOpuIssue);

                // Entity
                var chartColumnOpuEntity = new CategoryTablePotentialIncidentViewModel()
                {
                    Type = Constant.UAUCInsight.PreprocessingCategory.Entity
                };
                result.Add(chartColumnOpuEntity);

                // Location
                var chartColumnOpuLocation = new CategoryTablePotentialIncidentViewModel()
                {
                    Type = Constant.UAUCInsight.PreprocessingCategory.SpecLocation
                };
                result.Add(chartColumnOpuLocation);

                // Activity
                var chartColumnOpuActivity = new CategoryTablePotentialIncidentViewModel()
                {
                    Type = Constant.UAUCInsight.PreprocessingCategory.Activity
                };
                result.Add(chartColumnOpuActivity);

                // People
                var chartColumnOpuPeople = new CategoryTablePotentialIncidentViewModel()
                {
                    Type = Constant.UAUCInsight.PreprocessingCategory.People
                };
                result.Add(chartColumnOpuPeople);
            }

            #endregion

            #region Fake Data

            //var result = new List<PotentialColumnChartForOpuViewModel>()
            //{
            //    new PotentialColumnChartForOpuViewModel()
            //    {
            //        Type = "Issues",
            //        Items = new List<ColumnViewModel>()
            //        {
            //            new ColumnViewModel() { Name = "Not Wearing PPE", Value = 20 },
            //            new ColumnViewModel() { Name = "Shut Value", Value = 17 },
            //            new ColumnViewModel() { Name = "Mailfuntioned Pressure", Value = 15 },
            //            new ColumnViewModel() { Name = "Exposed Weather", Value = 15 },
            //        }
            //    },
            //    new PotentialColumnChartForOpuViewModel()
            //    {
            //        Type = "Entity",
            //        Items = new List<ColumnViewModel>()
            //        {
            //            new ColumnViewModel() { Name = "Valve", Value = 20 },
            //            new ColumnViewModel() { Name = "Water", Value = 17 },
            //        }
            //    },
            //    new PotentialColumnChartForOpuViewModel()
            //    {
            //        Type = "Locations",
            //        Items = new List<ColumnViewModel>()
            //        {
            //            new ColumnViewModel() { Name = "Deck", Value = 20 },
            //            new ColumnViewModel() { Name = "Flow", Value = 17 },
            //            new ColumnViewModel() { Name = "Other", Value = 15 },
            //        }
            //    },
            //    new PotentialColumnChartForOpuViewModel()
            //    {
            //        Type = "Activity",
            //        Items = new List<ColumnViewModel>()
            //        {
            //            new ColumnViewModel() { Name = "Finding", Value = 20 },
            //            new ColumnViewModel() { Name = "Obserfving", Value = 17 },
            //            new ColumnViewModel() { Name = "Accumsan", Value = 15 },
            //        }
            //    },
            //    new PotentialColumnChartForOpuViewModel()
            //    {
            //        Type = "People",
            //        Items = new List<ColumnViewModel>()
            //        {
            //            new ColumnViewModel() { Name = "Painter", Value = 20 },
            //            new ColumnViewModel() { Name = "Vitae Arcu Id", Value = 17 },
            //        }
            //    }
            //};

            #endregion

            return result;
        }
    }
}
