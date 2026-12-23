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
    public class GetZetoCategoryTablesV2Handler : BaseInsightDashboardHandler, ICommandHandler<GetZetoCategoryTablesCommand, List<ZetoCategoryTablesViewModel>>
    {
        public GetZetoCategoryTablesV2Handler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<List<ZetoCategoryTablesViewModel>> ExecuteAsync(GetZetoCategoryTablesCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.SummaryZetoCategoriesRepository.GetQuery()
                .Select(d => new UAUCInsightV2Dto()
                {
                    ObservationDateTime = d.ObservationDateTime,
                    IsStaff = d.IsStaff,
                    PotentialZetoId = d.ZetoId,
                    //ZetoDescription = d.ZetoDescription,
                    IsActiveMisc = d.Zeto.IsActiveMisc,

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
                    AiscObservationSource = null,
                });

            query = this.ApplyFilterV2(query, request);
            if (request.IsMisc)
                query = query.Where(d => d.IsActiveMisc);
            //query = query.Where(d => d.PotentialZetoId != null);
            //query = query.Where(d => d.ZetoDescription != Constant.UAUCInsight.PotentialZeto.NonAZeto);
            if (request.PotentialZetoId != null)
                query = query.Where(d => d.PotentialZetoId == request.PotentialZetoId);

            #region Filter by All Category

            var listAllCategories = query.GroupBy(d => d.CategoryType)
                .Select(grp => new ZetoCategoryTablesViewModel()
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

            var result = new List<ZetoCategoryTablesViewModel>();
            // Issue
            var issueItem = listAllCategories.FirstOrDefault(d => d.Type == Constant.UAUCInsight.PreprocessingCategory.Issue);
            result.Add(new ZetoCategoryTablesViewModel()
            {
                Type = Constant.UAUCInsight.PreprocessingCategory.Issue,
                Items = issueItem != null ? issueItem.Items : new List<ColumnViewModel>()
            });

            // Entity
            var entityItem = listAllCategories.FirstOrDefault(d => d.Type == Constant.UAUCInsight.PreprocessingCategory.Entity);
            result.Add(new ZetoCategoryTablesViewModel()
            {
                Type = Constant.UAUCInsight.PreprocessingCategory.Entity,
                Items = entityItem != null ? entityItem.Items : new List<ColumnViewModel>()
            });

            // Location
            var specLocationItem = listAllCategories.FirstOrDefault(d => d.Type == Constant.UAUCInsight.PreprocessingCategory.SpecLocation);
            result.Add(new ZetoCategoryTablesViewModel()
            {
                Type = Constant.UAUCInsight.PreprocessingCategory.SpecLocation,
                Items = specLocationItem != null ? specLocationItem.Items : new List<ColumnViewModel>()
            });

            // Activity
            var activityItem = listAllCategories.FirstOrDefault(d => d.Type == Constant.UAUCInsight.PreprocessingCategory.Activity);
            result.Add(new ZetoCategoryTablesViewModel()
            {
                Type = Constant.UAUCInsight.PreprocessingCategory.Activity,
                Items = activityItem != null ? activityItem.Items : new List<ColumnViewModel>()
            });

            // People
            var peopleItem = listAllCategories.FirstOrDefault(d => d.Type == Constant.UAUCInsight.PreprocessingCategory.People);
            result.Add(new ZetoCategoryTablesViewModel()
            {
                Type = Constant.UAUCInsight.PreprocessingCategory.People,
                Items = peopleItem != null ? peopleItem.Items : new List<ColumnViewModel>()
            });

            #endregion

            #region Fake Data

            //var result = new List<ZetoColumnChartForOpuViewModel>()
            //{
            //    new ZetoColumnChartForOpuViewModel()
            //    {
            //        Type = "Potential incident",
            //        Items = new List<ColumnViewModel>()
            //        {
            //            new ColumnViewModel() { Name = "Fire/Explosion", Value = 20 },
            //            new ColumnViewModel() { Name = "Illness/Injury", Value = 17 },
            //            new ColumnViewModel() { Name = "LOPC", Value = 15 },
            //        }
            //    },
            //    new ZetoColumnChartForOpuViewModel()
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
            //    new ZetoColumnChartForOpuViewModel()
            //    {
            //        Type = "Entity",
            //        Items = new List<ColumnViewModel>()
            //        {
            //            new ColumnViewModel() { Name = "Valve", Value = 20 },
            //            new ColumnViewModel() { Name = "Water", Value = 17 },
            //        }
            //    },
            //    new ZetoColumnChartForOpuViewModel()
            //    {
            //        Type = "Locations",
            //        Items = new List<ColumnViewModel>()
            //        {
            //            new ColumnViewModel() { Name = "Deck", Value = 20 },
            //            new ColumnViewModel() { Name = "Flow", Value = 17 },
            //            new ColumnViewModel() { Name = "Other", Value = 15 },
            //        }
            //    },
            //    new ZetoColumnChartForOpuViewModel()
            //    {
            //        Type = "Activity",
            //        Items = new List<ColumnViewModel>()
            //        {
            //            new ColumnViewModel() { Name = "Finding", Value = 20 },
            //            new ColumnViewModel() { Name = "Obserfving", Value = 17 },
            //            new ColumnViewModel() { Name = "Accumsan", Value = 15 },
            //        }
            //    },
            //    new ZetoColumnChartForOpuViewModel()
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
