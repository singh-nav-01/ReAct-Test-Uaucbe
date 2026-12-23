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
    public class GetHazardSubCategoryTablesV2Handler : BaseInsightDashboardHandler, ICommandHandler<GetHazardSubCategoryTablesCommand, List<HazardSubCategoryTableViewModel>>
    {
        public GetHazardSubCategoryTablesV2Handler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<List<HazardSubCategoryTableViewModel>> ExecuteAsync(GetHazardSubCategoryTablesCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);
            var query = unitOfWork.SummaryHazardCategoryExtensionRepository.GetQuery()
                .Select(d => new UAUCInsightV2Dto()
                {
                    ParentChecklistId = d.ParentChecklistId,
                    ParentChecklistName = d.ParentChecklistName,
                    ChecklistName = d.ChecklistName,
                    ObservationDateTime = d.ObservationDateTime,
                    IsStaff = d.IsStaff,
                    CategoryType = d.Type,
                    CategoryName = d.Name,
                    ReportCount = d.ReportCount,

                    LocationId = d.LocationId,
                    OpuId = d.OpuId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.OpuPdtId,
                    BuPdtId = d.BuPdtId,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                    AiscObservationSource = d.AiscObservationSource,
                });

            query = this.ApplyFilterV2(query, request);

            if (!string.IsNullOrEmpty(request.ParentChecklistName))
                query = query.Where(x => x.ParentChecklistName.Equals(request.ParentChecklistName));

            if (!string.IsNullOrEmpty(request.ChecklistName))
                query = query.Where(x => x.ChecklistName.Equals(request.ChecklistName));

            #region Filter by All Category

            var listAllCategories = query.GroupBy(d => d.CategoryType)
                .Select(grp => new HazardSubCategoryTableViewModel()
                {
                    Type = grp.Key,
                    Items = grp.GroupBy(c => c.CategoryName)
                        .Select(grpc => new ColumnViewModel()
                        {
                            Name = grpc.Key,
                            Value = grpc.Sum(d => d.ReportCount)
                        })
                        .OrderByDescending(d => d.Value)
                        .Take(request.Limit)
                        .ToList()
                })
                .ToList();

            var result = new List<HazardSubCategoryTableViewModel>();
            // Issue
            var issueItem = listAllCategories.FirstOrDefault(d => d.Type == Constant.UAUCInsight.PreprocessingCategory.Issue);
            result.Add(new HazardSubCategoryTableViewModel()
            {
                Type = Constant.UAUCInsight.PreprocessingCategory.Issue,
                Items = issueItem != null ? issueItem.Items : new List<ColumnViewModel>()
            });

            // Entity
            var entityItem = listAllCategories.FirstOrDefault(d => d.Type == Constant.UAUCInsight.PreprocessingCategory.Entity);
            result.Add(new HazardSubCategoryTableViewModel()
            {
                Type = Constant.UAUCInsight.PreprocessingCategory.Entity,
                Items = entityItem != null ? entityItem.Items : new List<ColumnViewModel>()
            });

            // Location
            var specLocationItem = listAllCategories.FirstOrDefault(d => d.Type == Constant.UAUCInsight.PreprocessingCategory.SpecLocation);
            result.Add(new HazardSubCategoryTableViewModel()
            {
                Type = Constant.UAUCInsight.PreprocessingCategory.SpecLocation,
                Items = specLocationItem != null ? specLocationItem.Items : new List<ColumnViewModel>()
            });

            // Activity
            var activityItem = listAllCategories.FirstOrDefault(d => d.Type == Constant.UAUCInsight.PreprocessingCategory.Activity);
            result.Add(new HazardSubCategoryTableViewModel()
            {
                Type = Constant.UAUCInsight.PreprocessingCategory.Activity,
                Items = activityItem != null ? activityItem.Items : new List<ColumnViewModel>()
            });

            // People
            var peopleItem = listAllCategories.FirstOrDefault(d => d.Type == Constant.UAUCInsight.PreprocessingCategory.People);
            result.Add(new HazardSubCategoryTableViewModel()
            {
                Type = Constant.UAUCInsight.PreprocessingCategory.People,
                Items = peopleItem != null ? peopleItem.Items : new List<ColumnViewModel>()
            });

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
