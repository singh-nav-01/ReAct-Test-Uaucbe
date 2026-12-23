//using Petronas.Core.Command;
//using Petronas.Core.Common;
//using Petronas.Data.Infrastructure;
//using Petronas.Data.Managers;
//using Petronas.Domain.Commands;
//using Petronas.Domain.Models;
//using Petronas.Domain.ViewModel;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//namespace Petronas.Domain.Handlers
//{
//    public class GetZetoCategoryTablesHandler : BaseInsightDashboardHandler, ICommandHandler<GetZetoCategoryTablesCommand, List<ZetoCategoryTablesViewModel>>
//    {
//        public GetZetoCategoryTablesHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
//        {
//        }

//        public async Task<List<ZetoCategoryTablesViewModel>> ExecuteAsync(GetZetoCategoryTablesCommand request)
//        {
//            await this.UpdateHierachyToRequestAsync(request);

//            var query = unitOfWork.UAUCReportRepository.GetQuery()
//                .Select(d => new UAUCInsightDto()
//                {
//                    Status = d.Status,
//                    ObservationDateTime = d.ObservationDateTime,
//                    PotentialZetoId = d.Analytic.PotentialZetoId,
//                    ZetoDescription = d.Analytic.PotentialZeto.ZetoDescription,
//                    IsActiveMisc = d.Analytic.PotentialZeto.IsActiveMisc,

//                    People = d.AnalyticPreprocessing.People,
//                    Entity = d.AnalyticPreprocessing.Entity,
//                    Issue = d.AnalyticPreprocessing.Issue,
//                    SpecLocation = d.AnalyticPreprocessing.SpecLocation,
//                    Activity = d.AnalyticPreprocessing.Activity,

//                    IsHideForUAUC = d.Location.IsHideForUAUC,
//                    LocationId = d.LocationId,
//                    OpuId = d.MDEnterpriseId,
//                    BuId = d.BuId,
//                });

//            if (request.IsMisc)
//                query = query.Where(d => d.IsActiveMisc);
//            query = query.Where(d => d.PotentialZetoId != null);
//            query = query.Where(d => d.ZetoDescription != Constant.UAUCInsight.PotentialZeto.NonAZeto);
//            if (request.PotentialZetoId != null)
//                query = query.Where(d => d.PotentialZetoId == request.PotentialZetoId);
//            query = this.ApplyFilter(query, request);

//            #region Filter by All Category

//            query = query.Where(d => (!string.IsNullOrEmpty(d.People) && d.People != "0")
//                || (!string.IsNullOrEmpty(d.Entity) && d.Entity != "0")
//                || (!string.IsNullOrEmpty(d.Issue) && d.Issue != "0")
//                || (!string.IsNullOrEmpty(d.SpecLocation) && d.SpecLocation != "0")
//                || (!string.IsNullOrEmpty(d.Activity) && d.Activity != "0"));

//            var listAllCategories = query.Select(d => new
//            {
//                d.People,
//                d.Entity,
//                d.Issue,
//                d.SpecLocation,
//                d.Activity,
//            })
//                .ToList();

//            var result = new List<ZetoCategoryTablesViewModel>();
//            if (listAllCategories.Any())
//            {
//                // Issue
//                var chartColumnOpuIssue = new ZetoCategoryTablesViewModel()
//                {
//                    Type = Constant.UAUCInsight.PreprocessingCategory.Issue
//                };
//                chartColumnOpuIssue.Items = listAllCategories.Where(d => !string.IsNullOrEmpty(d.Issue) && d.Issue != "0")
//                    .SelectMany(d => d.Issue.Split(new String[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
//                    .GroupBy(d => d)
//                    .Select(grp => new ColumnViewModel()
//                    {
//                        Name = grp.Key,
//                        Value = grp.Count()
//                    })
//                    .OrderByDescending(d => d.Value)
//                    .Take(request.Limit)
//                    .ToList();
//                result.Add(chartColumnOpuIssue);

//                // Entity
//                var chartColumnOpuEntity = new ZetoCategoryTablesViewModel()
//                {
//                    Type = Constant.UAUCInsight.PreprocessingCategory.Entity
//                };
//                chartColumnOpuEntity.Items = listAllCategories.Where(d => !string.IsNullOrEmpty(d.Entity) && d.Entity != "0")
//                    .SelectMany(d => d.Entity.Split(new String[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
//                    .GroupBy(d => d)
//                    .Select(grp => new ColumnViewModel()
//                    {
//                        Name = grp.Key,
//                        Value = grp.Count()
//                    })
//                    .OrderByDescending(d => d.Value)
//                    .Take(request.Limit)
//                    .ToList();
//                result.Add(chartColumnOpuEntity);

//                // Location
//                var chartColumnOpuLocation = new ZetoCategoryTablesViewModel()
//                {
//                    Type = Constant.UAUCInsight.PreprocessingCategory.SpecLocation
//                };
//                chartColumnOpuLocation.Items = listAllCategories.Where(d => !string.IsNullOrEmpty(d.SpecLocation) && d.SpecLocation != "0")
//                    .SelectMany(d => d.SpecLocation.Split(new String[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
//                    .GroupBy(d => d)
//                    .Select(grp => new ColumnViewModel()
//                    {
//                        Name = grp.Key,
//                        Value = grp.Count()
//                    })
//                    .OrderByDescending(d => d.Value)
//                    .Take(request.Limit)
//                    .ToList();
//                result.Add(chartColumnOpuLocation);

//                // Activity
//                var chartColumnOpuActivity = new ZetoCategoryTablesViewModel()
//                {
//                    Type = Constant.UAUCInsight.PreprocessingCategory.Activity
//                };
//                chartColumnOpuActivity.Items = listAllCategories.Where(d => !string.IsNullOrEmpty(d.Activity) && d.Activity != "0")
//                    .SelectMany(d => d.Activity.Split(new String[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
//                    .GroupBy(d => d)
//                    .Select(grp => new ColumnViewModel()
//                    {
//                        Name = grp.Key,
//                        Value = grp.Count()
//                    })
//                    .OrderByDescending(d => d.Value)
//                    .Take(request.Limit)
//                    .ToList();
//                result.Add(chartColumnOpuActivity);

//                // People
//                var chartColumnOpuPeople = new ZetoCategoryTablesViewModel()
//                {
//                    Type = Constant.UAUCInsight.PreprocessingCategory.People
//                };
//                chartColumnOpuPeople.Items = listAllCategories.Where(d => !string.IsNullOrEmpty(d.People) && d.People != "0")
//                    .SelectMany(d => d.People.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
//                    .GroupBy(d => d)
//                    .Select(grp => new ColumnViewModel()
//                    {
//                        Name = grp.Key,
//                        Value = grp.Count()
//                    })
//                    .OrderByDescending(d => d.Value)
//                    .Take(request.Limit)
//                    .ToList();
//                result.Add(chartColumnOpuPeople);
//            }
//            else
//            {
//                // Issue
//                var chartColumnOpuIssue = new ZetoCategoryTablesViewModel()
//                {
//                    Type = Constant.UAUCInsight.PreprocessingCategory.Issue
//                };
//                result.Add(chartColumnOpuIssue);

//                // Entity
//                var chartColumnOpuEntity = new ZetoCategoryTablesViewModel()
//                {
//                    Type = Constant.UAUCInsight.PreprocessingCategory.Entity
//                };
//                result.Add(chartColumnOpuEntity);

//                // Location
//                var chartColumnOpuLocation = new ZetoCategoryTablesViewModel()
//                {
//                    Type = Constant.UAUCInsight.PreprocessingCategory.SpecLocation
//                };
//                result.Add(chartColumnOpuLocation);

//                // Activity
//                var chartColumnOpuActivity = new ZetoCategoryTablesViewModel()
//                {
//                    Type = Constant.UAUCInsight.PreprocessingCategory.Activity
//                };
//                result.Add(chartColumnOpuActivity);

//                // People
//                var chartColumnOpuPeople = new ZetoCategoryTablesViewModel()
//                {
//                    Type = Constant.UAUCInsight.PreprocessingCategory.People
//                };
//                result.Add(chartColumnOpuPeople);
//            }

//            #endregion

//            #region Fake Data

//            //var result = new List<ZetoColumnChartForOpuViewModel>()
//            //{
//            //    new ZetoColumnChartForOpuViewModel()
//            //    {
//            //        Type = "Potential incident",
//            //        Items = new List<ColumnViewModel>()
//            //        {
//            //            new ColumnViewModel() { Name = "Fire/Explosion", Value = 20 },
//            //            new ColumnViewModel() { Name = "Illness/Injury", Value = 17 },
//            //            new ColumnViewModel() { Name = "LOPC", Value = 15 },
//            //        }
//            //    },
//            //    new ZetoColumnChartForOpuViewModel()
//            //    {
//            //        Type = "Issues",
//            //        Items = new List<ColumnViewModel>()
//            //        {
//            //            new ColumnViewModel() { Name = "Not Wearing PPE", Value = 20 },
//            //            new ColumnViewModel() { Name = "Shut Value", Value = 17 },
//            //            new ColumnViewModel() { Name = "Mailfuntioned Pressure", Value = 15 },
//            //            new ColumnViewModel() { Name = "Exposed Weather", Value = 15 },
//            //        }
//            //    },
//            //    new ZetoColumnChartForOpuViewModel()
//            //    {
//            //        Type = "Entity",
//            //        Items = new List<ColumnViewModel>()
//            //        {
//            //            new ColumnViewModel() { Name = "Valve", Value = 20 },
//            //            new ColumnViewModel() { Name = "Water", Value = 17 },
//            //        }
//            //    },
//            //    new ZetoColumnChartForOpuViewModel()
//            //    {
//            //        Type = "Locations",
//            //        Items = new List<ColumnViewModel>()
//            //        {
//            //            new ColumnViewModel() { Name = "Deck", Value = 20 },
//            //            new ColumnViewModel() { Name = "Flow", Value = 17 },
//            //            new ColumnViewModel() { Name = "Other", Value = 15 },
//            //        }
//            //    },
//            //    new ZetoColumnChartForOpuViewModel()
//            //    {
//            //        Type = "Activity",
//            //        Items = new List<ColumnViewModel>()
//            //        {
//            //            new ColumnViewModel() { Name = "Finding", Value = 20 },
//            //            new ColumnViewModel() { Name = "Obserfving", Value = 17 },
//            //            new ColumnViewModel() { Name = "Accumsan", Value = 15 },
//            //        }
//            //    },
//            //    new ZetoColumnChartForOpuViewModel()
//            //    {
//            //        Type = "People",
//            //        Items = new List<ColumnViewModel>()
//            //        {
//            //            new ColumnViewModel() { Name = "Painter", Value = 20 },
//            //            new ColumnViewModel() { Name = "Vitae Arcu Id", Value = 17 },
//            //        }
//            //    }
//            //};

//            #endregion

//            return result;
//        }
//    }
//}
