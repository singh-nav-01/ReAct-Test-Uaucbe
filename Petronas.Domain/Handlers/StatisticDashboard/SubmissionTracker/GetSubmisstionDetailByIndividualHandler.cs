using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.StatisticDashboard;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel.StatisticDashboard;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.StatisticDashboard.SubmissionTracker
{
    public class GetSubmisstionDetailByIndividualHandler : BaseStatisticDashboardHandler, ICommandHandler<GetSubmisstionDetailByIndividualCommand, PaginatedResult<SubmisstionDetailByIndividualViewModel>>
    {
        public GetSubmisstionDetailByIndividualHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<PaginatedResult<SubmisstionDetailByIndividualViewModel>> ExecuteAsync(GetSubmisstionDetailByIndividualCommand request)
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
                    OracleCompanyName = d.OracleCompanyName,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SponsoringDepartmentName = d.SponsoringDepartment.Name,
                    SubDepartmentId = d.SubDepartmentId,
                    SubDepartmentName = d.SubDepartment.Name,
                    IsSafeAct = d.IsSafeAct,
                    IsUnsafeAct = d.IsUnsafeAct,
                    IsUnsafeCondition = d.IsUnsafeCondition,
                    IsWFH = d.IsWFH,
                    Reporter = d.Reporter,
                    ReporterId = d.ReporterId,
                    HasImage = d.InsertedBy.ThumbnailPhoto != null,
                    IsNearMiss = d.IsNearMiss,

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsFromMobile = d.IsFromMobile,
                    IsGeneratedByPublicForm = d.IsGeneratedByPublicForm
                });

            query = query.Where(x => x.IsNearMiss == false);

            query = this.ApplyFilter(query, request);

            query = query.Where(d => d.ReporterId == request.ReporterId);

            var grpData = query
                           .GroupBy(x => new { x.Reporter, x.ReporterId, x.HasImage, x.OracleCompanyName, x.SponsoringDepartmentName, x.SubDepartmentName });


            var totalCount = await grpData.CountAsync();

            if (string.IsNullOrEmpty(request.OrderBy))
            {
                grpData = grpData.OrderByDescending(o => o.Key.ReporterId);
            }
            else
            {
                grpData = grpData.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }

            var result = (await grpData
                           .Skip(request.PageNumber * request.PageSize)
                           .Take(request.PageSize)
                           .ToListAsync())
                           .Select(grp =>
                           {
                               var totalUnSafeAct = grp.Count(x => x.IsUnsafeAct);
                               var totalUnSafeCondition = grp.Count(x => x.IsUnsafeCondition);
                               var totalSafeAct = grp.Count(x => x.IsSafeAct);
                               var totalWfh = grp.Count(x => x.IsWFH);

                               var total = totalUnSafeAct + totalUnSafeCondition + totalSafeAct + totalWfh;

                               return new SubmisstionDetailByIndividualViewModel
                               {
                                   ObserverReporter = new ViewModel.ObserverViewModel
                                   {
                                       UserId = grp.Key.ReporterId.Value,
                                       Name = grp.Key.Reporter,
                                       HasImage = grp.Key.HasImage
                                   },
                                   OracleCompanyName = grp.Key.OracleCompanyName,
                                   DepartmentName = grp.Key.SponsoringDepartmentName,
                                   SubDepartmentName = grp.Key.SubDepartmentName,
                                   TotalUnsafeAct = totalUnSafeAct,
                                   TotalUnsafeCondition = totalUnSafeCondition,
                                   TotalSafeAct = totalSafeAct,
                                   TotalWorkFromHome = totalWfh,
                                   Total = total
                               };
                           })
                           .ToList();

            return new PaginatedResult<SubmisstionDetailByIndividualViewModel>(
                              request.PageNumber,
                              request.PageSize,
                              totalCount,
                              result);
        }
    }
}
