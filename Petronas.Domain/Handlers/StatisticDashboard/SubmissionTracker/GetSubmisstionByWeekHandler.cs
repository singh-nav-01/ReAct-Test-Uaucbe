using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.StatisticDashboard;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel.StatisticDashboard;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.StatisticDashboard.SubmissionTracker
{
    public class GetSubmisstionByWeekHandler : BaseStatisticDashboardHandler, ICommandHandler<GetSubmisstionByWeekCommand, SubmisstionByWeekViewModel>
    {
        public GetSubmisstionByWeekHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<SubmisstionByWeekViewModel> ExecuteAsync(GetSubmisstionByWeekCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCStatisticDto()
                {
                    ObservationDateTime = d.ObservationDateTime,
                    ReportId = d.Id,
                    Status = d.Status,
                    IsStaff = d.IsStaff,

                    BuId = d.BuId,
                    OpuId = d.MDEnterpriseId,
                    LocationId = d.LocationId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                    OracleCompanyName = d.OracleCompanyName,
                    IsSafeAct = d.IsSafeAct,
                    IsUnsafeAct = d.IsUnsafeAct,
                    IsUnsafeCondition = d.IsUnsafeCondition,
                    IsWFH = d.IsWFH,
                    Reporter = d.Reporter,
                    ReporterId = d.ReporterId,
                    IsNearMiss = d.IsNearMiss,

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsFromMobile = d.IsFromMobile,
                    IsGeneratedByPublicForm = d.IsGeneratedByPublicForm
                });

            query = query.Where(x => x.IsNearMiss == false);

            query = this.ApplyFilter(query, request);

            query = query.Where(x => x.ReporterId.HasValue && x.Reporter != null);

            var results = new SubmisstionByWeekViewModel();

            var total = await query.CountAsync();

            var submisstionByWeekModel = new SubmisstionByWeekModel();

            foreach (var day in GetRangeDaysByMonth())
            {
                var value = query.Count(x => x.ObservationDateTime.Value.Day >= day.StartDay && x.ObservationDateTime.Value.Day <= day.EndDay);
                var color = string.Empty;
                var nameLabel = string.Empty;

                switch (day.StartDay)
                {
                    case 1:
                        {
                            color = "#dee439";
                            nameLabel = day.StartDay + "st - " + day.EndDay + "th";
                            break;
                        }
                    case 11:
                        {
                            color = "#5fbe41";
                            nameLabel = day.StartDay + "th - " + day.EndDay + "th";
                            break;
                        }
                    case 21:
                        {
                            color = "#d7561f";
                            nameLabel = day.StartDay + "st - " + day.EndDay + "st";
                            break;
                        }
                }
                results.Labels.Add(nameLabel);

                var data = new SubmisstionByWeekData()
                {
                    Name = nameLabel,
                    Color = color,
                    Y = value
                };

                submisstionByWeekModel.Data.Add(data);

                results.Total = total;
            }

            results.Items.Add(submisstionByWeekModel);

            return results;
        }
    }
}
