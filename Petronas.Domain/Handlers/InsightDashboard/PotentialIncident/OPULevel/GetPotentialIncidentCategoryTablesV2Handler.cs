//using Petronas.Core.Command;
//using Petronas.Core.Common;
//using Petronas.Data.Infrastructure;
//using Petronas.Data.Managers;
//using Petronas.Domain.Commands;
//using Petronas.Domain.Models;
//using Petronas.Domain.ViewModel;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//namespace Petronas.Domain.Handlers
//{
//    public class GetPotentialIncidentCategoryTablesV2Handler : BaseInsightDashboardHandler, ICommandHandler<GetPotentialIncidentCategoryTablesCommand, List<CategoryTablePotentialIncidentViewModel>>
//    {
//        public GetPotentialIncidentCategoryTablesV2Handler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
//        {
//        }

//        public async Task<List<CategoryTablePotentialIncidentViewModel>> ExecuteAsync(GetPotentialIncidentCategoryTablesCommand request)
//        {
//            await this.UpdateHierachyToRequestAsync(request);

//            var query = unitOfWork.SummaryPotentialIncidentCategoriesRepository.GetQuery()
//                .Select(d => new UAUCInsightDto()
//                {
//                    ObservationDateTime = d.ObservationDateTime,
//                    IllnessInjury = d.IllnessInjury,
//                    FireExplosion = d.FireExplosion,
//                    Lopc = d.Lopc,
//                    CategoryType = d.Type,
//                    CategoryName = d.Name,
//                    ReportCount = d.ReportCount,

//                    LocationId = d.LocationId,
//                    OpuId = d.OpuId,
//                    BuId = d.BuId,


//                });

//            // Filter
//            switch (request.Category)
//            {
//                case Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury:
//                    query = query.Where(x => x.IllnessInjury == true);
//                    break;
//                case Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion:
//                    query = query.Where(x => x.FireExplosion == true);
//                    break;
//                case Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort:
//                    query = query.Where(x => x.Lopc == true);
//                    break;

//            }

//            if (request.PotentialIncidentCategory != null)
//            {
//                var leafLocationIds = request.ChildLocations.Where(x => x.Id == request.PotentialIncidentCategory).SelectMany(x => x.LeafLocationIds);
//                if (leafLocationIds.Any())
//                    query = query.Where(d => d.LocationId == request.PotentialIncidentCategory || leafLocationIds.Contains(d.LocationId.Value));
//                else
//                    query = query.Where(d => d.LocationId == request.PotentialIncidentCategory);
//            }

//            if (request.StartDate != null)
//            {
//                var fromDate = request.StartDate.Value.Date;
//                query = query.Where(d => d.ObservationDateTime >= fromDate);
//            }
//            if (request.EndDate != null)
//            {
//                var toDate = request.EndDate.Value.Date.AddDays(1).AddSeconds(-1);
//                query = query.Where(d => d.ObservationDateTime <= toDate);
//            }
//            if (request.BuId != null)
//            {
//                query = query.Where(d => d.BuId == request.BuId);
//            }
//            if (request.OpuId != null)
//            {
//                query = query.Where(d => d.OpuId == request.OpuId);
//            }
//            if (request.LocationId != null)
//            {
//                if (request.LocationLeafIds.Any())
//                    query = query.Where(d => d.LocationId == request.LocationId || request.LocationLeafIds.Contains(d.LocationId.Value));
//                else
//                    query = query.Where(d => d.LocationId == request.LocationId);
//            }

//            var listAllCategories = query.GroupBy(d => d.CategoryType)
//                .Select(grp => new CategoryTablePotentialIncidentViewModel()
//                {
//                    Type = grp.Key,
//                    Items = grp.GroupBy(c => c.CategoryName)
//                        .Select(grpc => new ColumnViewModel()
//                        {
//                            Name = grpc.Key,
//                            Value = grpc.Sum(d => d.ReportCount)
//                        })
//                        .OrderByDescending(d => d.Value)
//                        .Take(request.Limit)
//                        .ToList()
//                })
//                .ToList();

//            var result = new List<CategoryTablePotentialIncidentViewModel>();
//            // Issue
//            var issueItem = listAllCategories.FirstOrDefault(d => d.Type == Constant.UAUCInsight.PreprocessingCategory.Issue);
//            result.Add(new CategoryTablePotentialIncidentViewModel()
//            {
//                Type = Constant.UAUCInsight.PreprocessingCategory.Issue,
//                Items = issueItem != null ? issueItem.Items : new List<ColumnViewModel>()
//            });

//            // Entity
//            var entityItem = listAllCategories.FirstOrDefault(d => d.Type == Constant.UAUCInsight.PreprocessingCategory.Entity);
//            result.Add(new CategoryTablePotentialIncidentViewModel()
//            {
//                Type = Constant.UAUCInsight.PreprocessingCategory.Entity,
//                Items = entityItem != null ? entityItem.Items : new List<ColumnViewModel>()
//            });

//            // Location
//            var specLocationItem = listAllCategories.FirstOrDefault(d => d.Type == Constant.UAUCInsight.PreprocessingCategory.SpecLocation);
//            result.Add(new CategoryTablePotentialIncidentViewModel()
//            {
//                Type = Constant.UAUCInsight.PreprocessingCategory.SpecLocation,
//                Items = specLocationItem != null ? specLocationItem.Items : new List<ColumnViewModel>()
//            });

//            // Activity
//            var activityItem = listAllCategories.FirstOrDefault(d => d.Type == Constant.UAUCInsight.PreprocessingCategory.Activity);
//            result.Add(new CategoryTablePotentialIncidentViewModel()
//            {
//                Type = Constant.UAUCInsight.PreprocessingCategory.Activity,
//                Items = activityItem != null ? activityItem.Items : new List<ColumnViewModel>()
//            });

//            // People
//            var peopleItem = listAllCategories.FirstOrDefault(d => d.Type == Constant.UAUCInsight.PreprocessingCategory.People);
//            result.Add(new CategoryTablePotentialIncidentViewModel()
//            {
//                Type = Constant.UAUCInsight.PreprocessingCategory.People,
//                Items = peopleItem != null ? peopleItem.Items : new List<ColumnViewModel>()
//            });

//            #region Fake Data

//            //var result = new List<PotentialColumnChartForOpuViewModel>()
//            //{
//            //    new PotentialColumnChartForOpuViewModel()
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
//            //    new PotentialColumnChartForOpuViewModel()
//            //    {
//            //        Type = "Entity",
//            //        Items = new List<ColumnViewModel>()
//            //        {
//            //            new ColumnViewModel() { Name = "Valve", Value = 20 },
//            //            new ColumnViewModel() { Name = "Water", Value = 17 },
//            //        }
//            //    },
//            //    new PotentialColumnChartForOpuViewModel()
//            //    {
//            //        Type = "Locations",
//            //        Items = new List<ColumnViewModel>()
//            //        {
//            //            new ColumnViewModel() { Name = "Deck", Value = 20 },
//            //            new ColumnViewModel() { Name = "Flow", Value = 17 },
//            //            new ColumnViewModel() { Name = "Other", Value = 15 },
//            //        }
//            //    },
//            //    new PotentialColumnChartForOpuViewModel()
//            //    {
//            //        Type = "Activity",
//            //        Items = new List<ColumnViewModel>()
//            //        {
//            //            new ColumnViewModel() { Name = "Finding", Value = 20 },
//            //            new ColumnViewModel() { Name = "Obserfving", Value = 17 },
//            //            new ColumnViewModel() { Name = "Accumsan", Value = 15 },
//            //        }
//            //    },
//            //    new PotentialColumnChartForOpuViewModel()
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
