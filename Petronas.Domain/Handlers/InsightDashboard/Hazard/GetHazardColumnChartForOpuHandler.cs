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
    public class GetHazardColumnChartForOpuHandler : BaseInsightDashboardHandler, ICommandHandler<GetHazardColumnChartForOpuCommand, List<HazardColumnChartForOpuViewModel>>
    {
        public GetHazardColumnChartForOpuHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<List<HazardColumnChartForOpuViewModel>> ExecuteAsync(GetHazardColumnChartForOpuCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto
                {
                    ReportId = d.Id,
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,
                    ParentChecklistIds = d.UAUCReportChecklists.Where(x => x.ParentChecklistId == request.OrganizationId).Select(c => c.ParentChecklistId),

                    People = d.AnalyticPreprocessing.People,
                    Entity = d.AnalyticPreprocessing.Entity,
                    Issue = d.AnalyticPreprocessing.Issue,
                    SpecLocation = d.AnalyticPreprocessing.SpecLocation,
                    Activity = d.AnalyticPreprocessing.Activity,

                    LocationId = d.LocationId,
                    OpuId = d.MDEnterpriseId,
                    BuId = d.BuId
                });

            query = query.Where(x => x.ParentChecklistIds.Any());

            query = this.ApplyFilter(query, request);

            var lstPeopleCategories = query.Where(d => !string.IsNullOrEmpty(d.People) && d.People != "0")
                .Select(d => d.People).ToList();
            var lstEntityCategories = query.Where(d => !string.IsNullOrEmpty(d.Entity) && d.Entity != "0")
                .Select(d => d.Entity).ToList();
            var lstIssueCategories = query.Where(d => !string.IsNullOrEmpty(d.Issue) && d.Issue != "0")
                .Select(d => d.Issue).ToList();
            var lstSpecLocationCategories = query.Where(d => !string.IsNullOrEmpty(d.SpecLocation) && d.SpecLocation != "0")
                .Select(d => d.SpecLocation).ToList();
            var lstActivityCategories = query.Where(d => !string.IsNullOrEmpty(d.Activity) && d.Activity != "0")
                .Select(d => d.Activity).ToList();

            #region Add Data to List

            var result = new List<HazardColumnChartForOpuViewModel>();

            if (lstPeopleCategories.Any())
            {
                var peopleItem = new HazardColumnChartForOpuViewModel
                {
                    Type = Constant.UAUCInsight.PreprocessingCategory.People,
                    Items = lstPeopleCategories.SelectMany(d => d.Split(new String[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                            .GroupBy(d => d)
                            .Select(grp => new ColumnViewModel()
                            {
                                Name = grp.Key,
                                Value = grp.Count()
                            })
                            .OrderByDescending(d => d.Value)
                            .Take(request.Limit)
                            .ToList()
                };

                result.Add(peopleItem);
            }

            if (lstEntityCategories.Any())
            {
                var entityItem = new HazardColumnChartForOpuViewModel
                {
                    Type = Constant.UAUCInsight.PreprocessingCategory.Entity,
                    Items = lstEntityCategories.SelectMany(d => d.Split(new String[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                            .GroupBy(d => d)
                            .Select(grp => new ColumnViewModel()
                            {
                                Name = grp.Key,
                                Value = grp.Count()
                            })
                            .OrderByDescending(d => d.Value)
                            .Take(request.Limit)
                            .ToList()
                };

                result.Add(entityItem);
            }

            if (lstIssueCategories.Any())
            {
                var issueItem = new HazardColumnChartForOpuViewModel
                {
                    Type = Constant.UAUCInsight.PreprocessingCategory.Issue,
                    Items = lstIssueCategories.SelectMany(d => d.Split(new String[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                            .GroupBy(d => d)
                            .Select(grp => new ColumnViewModel()
                            {
                                Name = grp.Key,
                                Value = grp.Count()
                            })
                            .OrderByDescending(d => d.Value)
                            .Take(request.Limit)
                            .ToList()
                };

                result.Add(issueItem);
            }

            if (lstSpecLocationCategories.Any())
            {
                var locationItem = new HazardColumnChartForOpuViewModel
                {
                    Type = Constant.UAUCInsight.PreprocessingCategory.SpecLocation,
                    Items = lstSpecLocationCategories.SelectMany(d => d.Split(new String[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                            .GroupBy(d => d)
                            .Select(grp => new ColumnViewModel()
                            {
                                Name = grp.Key,
                                Value = grp.Count()
                            })
                            .OrderByDescending(d => d.Value)
                            .Take(request.Limit)
                            .ToList()
                };

                result.Add(locationItem);
            }

            if (lstActivityCategories.Any())
            {
                var activityItem = new HazardColumnChartForOpuViewModel
                {
                    Type = Constant.UAUCInsight.PreprocessingCategory.Activity,
                    Items = lstActivityCategories.SelectMany(d => d.Split(new String[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                            .GroupBy(d => d)
                            .Select(grp => new ColumnViewModel()
                            {
                                Name = grp.Key,
                                Value = grp.Count()
                            })
                            .OrderByDescending(d => d.Value)
                            .Take(request.Limit)
                            .ToList()
                };

                result.Add(activityItem);
            }

            #endregion

            #region Fake Data

            //var result = new List<HazardColumnChartForOpuViewModel>()
            //{
            //    new HazardColumnChartForOpuViewModel()
            //    {
            //        Type = "Potential incident",
            //        Items = new List<ColumnViewModel>()
            //        {
            //            new ColumnViewModel() { Name = "Fire/Explosion", Value = 20 },
            //            new ColumnViewModel() { Name = "Illness/Injury", Value = 17 },
            //            new ColumnViewModel() { Name = "LOPC", Value = 15 },
            //        }
            //    },
            //    new HazardColumnChartForOpuViewModel()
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
            //    new HazardColumnChartForOpuViewModel()
            //    {
            //        Type = "Entity",
            //        Items = new List<ColumnViewModel>()
            //        {
            //            new ColumnViewModel() { Name = "Valve", Value = 20 },
            //            new ColumnViewModel() { Name = "Water", Value = 17 },
            //        }
            //    },
            //    new HazardColumnChartForOpuViewModel()
            //    {
            //        Type = "Locations",
            //        Items = new List<ColumnViewModel>()
            //        {
            //            new ColumnViewModel() { Name = "Deck", Value = 20 },
            //            new ColumnViewModel() { Name = "Flow", Value = 17 },
            //            new ColumnViewModel() { Name = "Other", Value = 15 },
            //        }
            //    },
            //    new HazardColumnChartForOpuViewModel()
            //    {
            //        Type = "Activity",
            //        Items = new List<ColumnViewModel>()
            //        {
            //            new ColumnViewModel() { Name = "Finding", Value = 20 },
            //            new ColumnViewModel() { Name = "Obserfving", Value = 17 },
            //            new ColumnViewModel() { Name = "Accumsan", Value = 15 },
            //        }
            //    },
            //    new HazardColumnChartForOpuViewModel()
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
