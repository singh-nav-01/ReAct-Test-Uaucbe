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
    public class GetUAUCTotalObservationHandler : BaseStatisticDashboardHandler, ICommandHandler<GetUAUCTotalObservationCommand, UAUCTotalObservationViewModel>
    {
        public GetUAUCTotalObservationHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {

        }

        public async Task<UAUCTotalObservationViewModel> ExecuteAsync(GetUAUCTotalObservationCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCStatisticDto()
                {
                    ReportId = d.Id,
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,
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
                    IsNearMiss = d.IsNearMiss,

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                    IsFromMobile = d.IsFromMobile,
                    IsGeneratedByPublicForm = d.IsGeneratedByPublicForm
                });

            query = query.Where(x => x.IsNearMiss == false);
            query = this.ApplyFilter(query, request);

            var uAucReportClQuery = unitOfWork.UAUCReportChecklistRepository.GetQuery();
            var checkListQuery = unitOfWork.MDCheckListRepository.GetQuery(true).Where(c => c.Type != Constant.UAUC.EnumerationItemName.HazardClassification.WorkFromHome);

            var reportChecklistQuery = from ucl in uAucReportClQuery
                                       join q in query on ucl.UAUCReportId equals q.ReportId
                                       join c in checkListQuery on ucl.ChecklistId equals c.Id
                                       select new
                                       {
                                           UaucReportId = ucl.UAUCReportId,
                                           ParentName = ucl.ParentChecklist.Name ?? c.Name,
                                       };

            var result = new UAUCTotalObservationViewModel();

            result.Total = await reportChecklistQuery.GroupBy(t => new { t.ParentName, t.UaucReportId }).CountAsync();
            return result;
        }
    }
}
