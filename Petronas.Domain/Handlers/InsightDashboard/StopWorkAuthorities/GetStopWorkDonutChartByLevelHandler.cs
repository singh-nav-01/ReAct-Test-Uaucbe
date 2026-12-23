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
    public class GetStopWorkDonutChartByLevelHandler : BaseInsightDashboardHandler, ICommandHandler<GetStopWorkDonutChartByLevelCommand, StopWorkDonutChartByLevelViewModel>
    {
        public GetStopWorkDonutChartByLevelHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<StopWorkDonutChartByLevelViewModel> ExecuteAsync(GetStopWorkDonutChartByLevelCommand request)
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
                    LevelName = d.Level.Name,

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

            var result = new StopWorkDonutChartByLevelViewModel();

            result.Items = query.GroupBy(d => new { LevelId = d.LevelId.Value, d.LevelName })
                .Select(gr => new BaseChartViewModel()
                {
                    //IsMisc = request.IsMisc,
                    Id = gr.Key.LevelId,
                    Name = gr.Key.LevelName,
                    Value = gr.Count()
                })
                .OrderBy(d => d.Name)
                .ToList();

            // Set Color Code
            result.Items.ForEach(i =>
            {
                if (i.Name.Contains("Level 1"))
                {
                    i.Name = Constant.UAUCInsight.StopWorkLevel.Level1;
                    i.Color = Constant.UAUCInsight.StopWorkLevelColor.Level1;
                }
                else if (i.Name.Contains("Level 2"))
                {
                    i.Name = Constant.UAUCInsight.StopWorkLevel.Level2;
                    i.Color = Constant.UAUCInsight.StopWorkLevelColor.Level2;
                }
                else if (i.Name.Contains("Level 3"))
                {
                    i.Name = Constant.UAUCInsight.StopWorkLevel.Level3;
                    i.Color = Constant.UAUCInsight.StopWorkLevelColor.Level3;
                }
            });

            return result;
        }
    }
}
