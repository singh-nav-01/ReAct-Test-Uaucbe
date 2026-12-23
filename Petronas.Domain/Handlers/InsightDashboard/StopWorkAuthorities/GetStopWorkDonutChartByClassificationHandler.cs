using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetStopWorkDonutChartByClassificationHandler : BaseInsightDashboardHandler, ICommandHandler<GetStopWorkDonutChartByClassificationCommand, StopWorkDonutChartByClassificationViewModel>
    {
        public GetStopWorkDonutChartByClassificationHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<StopWorkDonutChartByClassificationViewModel> ExecuteAsync(GetStopWorkDonutChartByClassificationCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    IsUnsafeAct = d.IsUnsafeAct,
                    IsUnsafeCondition = d.IsUnsafeCondition,
                    IsSafeAct = d.IsSafeAct,

                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,
                    StopWork = d.StopWork,
                    SwaCategoryId = d.MDSWACategoryId,
                    StopWorkCategory = d.SWACategory.Name,
                    StopWorkCategoryColorCode = d.SWACategory.ColorCode,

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
            query = query.Where(d => d.StopWork == true);
            query = query.Where(d => d.SwaCategoryId != null);
            switch (request.HazardClassification)
            {
                case Constant.UAUC.HazardClassification.UnsafeAct:
                    query = query.Where(d => d.IsUnsafeAct);
                    break;
                case Constant.UAUC.HazardClassification.UnsafeCondition:
                    query = query.Where(d => d.IsUnsafeCondition);
                    break;
                case Constant.UAUC.HazardClassification.SafeAct:
                    query = query.Where(d => d.IsSafeAct);
                    break;
                default:
                    break;
            }
            query = this.ApplyFilter(query, request);

            var result = new StopWorkDonutChartByClassificationViewModel();

            result.Items = query.GroupBy(d => new { d.StopWorkCategory, d.StopWorkCategoryColorCode })
                .Select(gr => new BaseChartViewModel()
                {
                    IsMisc = request.IsMisc,
                    Name = gr.Key.StopWorkCategory,
                    Color = gr.Key.StopWorkCategoryColorCode,
                    Value = gr.Count()
                })
                .OrderByDescending(d => d.Value)
                .ToList();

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

            //result.Items = lstChartModel.Where(d => d.Value > 0).ToList();

            //var random = new Random();
            //foreach (var item in result.Items)
            //{
            //    item.Color = string.Format("#{0:X6}", random.Next(0x1000000));
            //}

            #region Fake Data
            //switch (request.HazardClassification)
            //{
            //    case Constant.UAUC.HazardClassification.UnsafeAct:
            //        result.Total = 12;
            //        result.Items = new List<BaseChartViewModel>()
            //        {
            //            new BaseChartViewModel() { Name = "Non-Compliance", Value = 15, Color = "#134a9a" },
            //            new BaseChartViewModel() { Name = "No authorization or certification", Value = 10, Color = "#4f75ba" },
            //            new BaseChartViewModel() { Name = "Incorrect procedure or pratices", Value = 10, Color = "#0499b8" },
            //            new BaseChartViewModel() { Name = "Zeto Violation", Value = 15, Color = "#04bac9" },
            //            new BaseChartViewModel() { Name = "Other", Value = 50, Color = "#70cce2" },
            //        };
            //        break;
            //    case Constant.UAUC.HazardClassification.UnsafeCondition:
            //        result.Total = 35;
            //        result.Items = new List<BaseChartViewModel>()
            //        {
            //            new BaseChartViewModel() { Name = "Incident or emergency", Value = 8, Color = "#cfcade" },
            //            new BaseChartViewModel() { Name = "Hazardous material", Value = 12, Color = "#00a49d" },
            //            new BaseChartViewModel() { Name = "weather", Value = 79, Color = "#FFBE4F" },
            //            new BaseChartViewModel() { Name = "Equipment integrity", Value = 15, Color = "#9ad8d2" },
            //            new BaseChartViewModel() { Name = "Abnormal process operating condition", Value = 12, Color = "#ffbe4f" },
            //            new BaseChartViewModel() { Name = "Wrong or incomplete", Value = 13, Color = "#58478d" },
            //            new BaseChartViewModel() { Name = "Other", Value = 20, Color = "#7572ae" },
            //        };
            //        break;
            //    default:
            //        break;
            //}
            #endregion

            return result;
        }
    }
}
