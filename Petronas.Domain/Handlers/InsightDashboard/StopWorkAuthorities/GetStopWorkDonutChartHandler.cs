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
    public class GetStopWorkDonutChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetStopWorkDonutChartCommand, StopWorkDonutChartViewModel>
    {
        public GetStopWorkDonutChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<StopWorkDonutChartViewModel> ExecuteAsync(GetStopWorkDonutChartCommand request)
        {
            var query = unitOfWork.UAUCReportRepository.GetQuery()
                  .Select(d => new UAUCInsightDto()
                  {
                      IsUnsafeAct = d.IsUnsafeAct,
                      IsUnsafeCondition = d.IsUnsafeCondition,
                      IsSafeAct = d.IsSafeAct,

                      Status = d.Status,
                      ObservationDateTime = d.ObservationDateTime,
                      StopWork = d.StopWork,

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
            var groupDataItems = query.GroupBy(d => new { d.IsUnsafeAct, d.IsUnsafeCondition })
               .Select(grp => new
               {
                   IsUnsafeAct = grp.Key.IsUnsafeAct,
                   IsUnsafeCondition = grp.Key.IsUnsafeCondition,
                   Total = grp.Count()
               })
               .ToList();

            var result = new StopWorkDonutChartViewModel()
            {
                Total = groupDataItems.Sum(d => d.Total)
            };
            result.Items = new List<StopWorkDonutChartModel>()
            {
                new StopWorkDonutChartModel()
                {
                    Name = Constant.UAUC.HazardClassification.UnsafeAct,
                    Color = Constant.UAUCInsight.HazardClassificationColor.UnsafeAct,
                    Value = groupDataItems.Where(d => d.IsUnsafeAct).Sum(d => d.Total)
                },
                new StopWorkDonutChartModel()
                {
                    Name = Constant.UAUC.HazardClassification.UnsafeCondition,
                    Color = Constant.UAUCInsight.HazardClassificationColor.UnsafeCondition,
                    Value = groupDataItems.Where(d => d.IsUnsafeCondition).Sum(d => d.Total)
                },
            };
            result.Items = result.Items.Where(d => d.Value > 0).ToList();

            return result;
        }
    }
}
