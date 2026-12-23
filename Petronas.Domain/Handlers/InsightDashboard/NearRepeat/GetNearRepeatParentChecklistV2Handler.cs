using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Extensions;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetNearRepeatParentChecklistV2Handler : BaseInsightDashboardHandler, ICommandHandler<GetNearRepeatParentChecklistCommand, NearRepeatParentCheclistViewModel>
    {
        public GetNearRepeatParentChecklistV2Handler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<NearRepeatParentCheclistViewModel> ExecuteAsync(GetNearRepeatParentChecklistCommand request)
        {
            await UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.SummaryNearRepeatParentChecklistDetailsRepository.GetQuery(d => d.ParentChecklistId != null)
                .Select(d => new UAUCInsightV2Dto()
                {
                    IllnessInjury = d.IllnessInjury,
                    FireExplosion = d.FireExplosion,
                    Lopc = d.Lopc,
                    ParentChecklistId = d.ParentChecklistId,
                    ParentChecklistName = d.ParentChecklist.Name,
                    Duplicate = d.Duplicate,
                    IsStaff = d.IsStaff,
                    ReportCount = d.ReportCount,

                    LocationId = d.LocationId,
                    OpuId = d.OpuId,
                    BuId = d.BuId,
                    BuPdtId = d.BuPdtId,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                    AiscObservationSource = d.AiscObservationSource,
                });

            query = this.ApplyFilterV2(query, request, false);
            switch (request.TabName)
            {
                case Constant.UAUCInsight.TabName.CORPORATION:
                case Constant.UAUCInsight.TabName.BU:
                    query = query.Where(d => d.Duplicate == (byte)Model.Enums.UAUCNearRepeatType.NearRepeat
                        || d.Duplicate == (byte)Model.Enums.UAUCNearRepeatType.Duplicate); // remove request: NR tab is equal to both Duplicate = 1 and Duplicate = 0
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    break;
                default:
                    break;
            }

            switch (request.PotentialIncidentCategory)
            {
                case Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury:
                    query = query.Where(d => d.IllnessInjury == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion:
                    query = query.Where(d => d.FireExplosion == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort:
                    query = query.Where(d => d.Lopc == true);
                    break;
                default:
                    break;
            }

            if (request.ParentChecklistName != null)
                query = query.Where(d => d.ParentChecklistName == request.ParentChecklistName);

            var result = new NearRepeatParentCheclistViewModel();
            var groupDataItems = query.GroupBy(d => new { d.ParentChecklistName })
                .Select(gr => new BaseChartViewModel()
                {
                    Name = gr.Key.ParentChecklistName,
                    Value = gr.Sum(d => d.ReportCount)
                })
                .OrderByDescending(d => d.Value)
                .ToList();

            result.Items = groupDataItems.SplitList(request.Top);

            //var listParentChecklistId = groupDataItems.Where(d => d.ParentChecklistId != null)
            //    .Select(d => d.ParentChecklistId.Value);
            //var listChecklistId = groupDataItems.Where(d => d.ParentChecklistId == null)
            //    .Select(d => d.ChecklistId);
            //var lstUnionCategoryId = listParentChecklistId.Union(listChecklistId).ToList();

            //// Get Root Checklist
            //var categoryItems = unitOfWork.MDCheckListRepository.GetQuery(d => d.ParentId == null && lstUnionCategoryId.Contains(d.Id))
            //    .Select(d => new
            //    {
            //        Id = d.Id,
            //        Name = d.Name,
            //    })
            //    .ToList();

            //var lstChartModel = new List<BaseChartViewModel>();
            //foreach (var categoryItem in categoryItems)
            //{
            //    var chartViewModel = new BaseChartViewModel()
            //    {
            //        Name = categoryItem.Name,
            //    };
            //    chartViewModel.Value = groupDataItems.Where(d => d.ChecklistId == categoryItem.Id || d.ParentChecklistId == categoryItem.Id).Sum(d => d.Value);

            //    lstChartModel.Add(chartViewModel);
            //}

            //result.Items = lstChartModel.OrderByDescending(d => d.Value).ToList().SplitList(request.Top);

            #region Fake Data
            //var result = new NearRepeatColumnChartViewModel
            //{
            //    MaxValue = 25,
            //    Items = new List<List<BaseChartViewModel>>
            //    {
            //        new List<BaseChartViewModel>()
            //        {
            //            new BaseChartViewModel { Name = "Leaked Equipment", Value = 25 },
            //            new BaseChartViewModel { Name = "Scattered/Left object", Value = 17 },
            //            new BaseChartViewModel { Name = "Leaked Plug", Value = 13 },
            //            new BaseChartViewModel { Name = "Hazard Housekeeping", Value = 10 },
            //            new BaseChartViewModel { Name = "Oil Leakage", Value = 8 }
            //        }
            //    }
            //};
            #endregion

            return result;
        }
    }
}
