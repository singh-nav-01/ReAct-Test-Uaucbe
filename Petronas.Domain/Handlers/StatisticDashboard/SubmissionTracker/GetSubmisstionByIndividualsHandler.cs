using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.StatisticDashboard;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel.StatisticDashboard;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.StatisticDashboard
{
    public class GetSubmisstionByIndividualsHandler : BaseStatisticDashboardHandler, ICommandHandler<GetSubmisstionByIndividualsCommand, SubmisstionByIndividualsViewModel>
    {
        public GetSubmisstionByIndividualsHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<SubmisstionByIndividualsViewModel> ExecuteAsync(GetSubmisstionByIndividualsCommand request)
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

            var data = await query
                          .Where(x => x.ReporterId.HasValue && x.Reporter != null)
                          .GroupBy(x => new { x.Reporter, x.ReporterId, x.IsStaff })
                          .Select(x => new SubmisstionByIndividualsModel
                          {
                              ReporterId = x.Key.ReporterId,
                              Name = x.Key.Reporter,
                              Value = x.Count(),
                              ReporterType = x.Key.IsStaff ? Constant.UAUCInsight.ReporterType.Staff : Constant.UAUCInsight.ReporterType.Contractor,
                          })
                          .OrderByDescending(x => x.Value)
                          .ToListAsync();

            return new SubmisstionByIndividualsViewModel
            {
                Items = data
            };
        }
    }
}
