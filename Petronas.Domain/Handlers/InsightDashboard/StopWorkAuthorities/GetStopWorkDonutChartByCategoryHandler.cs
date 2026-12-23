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
    public class GetStopWorkDonutChartByCategoryHandler : BaseInsightDashboardHandler, ICommandHandler<GetStopWorkDonutChartByCategoryCommand, StopWorkDonutChartByCategoryViewModel>
    {
        public GetStopWorkDonutChartByCategoryHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<StopWorkDonutChartByCategoryViewModel> ExecuteAsync(GetStopWorkDonutChartByCategoryCommand request)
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
                    LevelId = d.LevelId,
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
            query = query.Where(d => d.LevelId != null);
            query = query.Where(d => d.SwaCategoryId != null);
            if (request.LevelId != null)
                query = query.Where(d => d.LevelId == request.LevelId);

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

            var result = new StopWorkDonutChartByCategoryViewModel();

            result.Items = query.GroupBy(d => new { SWACategoryId = d.SwaCategoryId.Value, d.StopWorkCategory, d.StopWorkCategoryColorCode })
                .Select(gr => new BaseChartViewModel()
                {
                    Id = gr.Key.SWACategoryId,
                    Name = gr.Key.StopWorkCategory,
                    Color = gr.Key.StopWorkCategoryColorCode,
                    Value = gr.Count()
                })
                .OrderByDescending(d => d.Name)
                .ToList();

            return result;
        }
    }
}
