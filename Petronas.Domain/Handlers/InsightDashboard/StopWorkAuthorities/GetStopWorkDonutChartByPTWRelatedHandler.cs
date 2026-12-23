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
    public class GetStopWorkDonutChartByPTWRelatedHandler : BaseInsightDashboardHandler, ICommandHandler<GetStopWorkDonutChartByPTWRelatedCommand, StopWorkDonutChartByPTWRelatedViewModel>
    {
        public GetStopWorkDonutChartByPTWRelatedHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<StopWorkDonutChartByPTWRelatedViewModel> ExecuteAsync(GetStopWorkDonutChartByPTWRelatedCommand request)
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
                    LevelId = d.LevelId,
                    PtwRelated = d.PtwRelated == true ? Constant.UAUCInsight.StopWorkIsPtwRelated.Yes : Constant.UAUCInsight.StopWorkIsPtwRelated.No,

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
            query = query.Where(d => d.LevelId != null);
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

            var result = new StopWorkDonutChartByPTWRelatedViewModel();

            result.Items = query.GroupBy(d => d.PtwRelated)
                .Select(gr => new BaseChartViewModel()
                {
                    Name = gr.Key,
                    Value = gr.Count()
                })
                .OrderByDescending(d => d.Name)
                .ToList();

            // Set Color Code
            result.Items.ForEach(i =>
            {
                switch (i.Name)
                {
                    case Constant.UAUCInsight.StopWorkIsPtwRelated.Yes:
                        i.Color = Constant.UAUCInsight.StopWorkIsPtwRelatedColor.Yes;
                        break;
                    case Constant.UAUCInsight.StopWorkIsPtwRelated.No:
                        i.Color = Constant.UAUCInsight.StopWorkIsPtwRelatedColor.No;
                        break;
                }
            });

            return result;
        }
    }
}
