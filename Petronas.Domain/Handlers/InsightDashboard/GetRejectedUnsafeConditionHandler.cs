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
    public class GetRejectedUnsafeConditionHandler : BaseInsightDashboardHandler, ICommandHandler<GetRejectedUnsafeConditionCommand, RejectedUnsafeConditionViewModel>
    {
        public GetRejectedUnsafeConditionHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<RejectedUnsafeConditionViewModel> ExecuteAsync(GetRejectedUnsafeConditionCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,

                    IsUnsafeCondition = d.IsUnsafeCondition,
                    UniquelyRejected = d.Analytic.UniquelyRejected,
                    //RejectedType = d.Analytic.UniquelyRejected == 1 ? "Uniquely Rejected Report" : "Rejected Similar to Approved Report",

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                    IsStaff = d.IsStaff,
                    LocationId = d.LocationId,
                    OpuId = d.MDEnterpriseId,
                    BuId = d.BuId,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                    IsNearMiss = d.IsNearMiss,
                });

            query = query.Where(x => x.IsNearMiss == false);

            #region Filter
            // filter by status Pending Endorsement
            query = query.Where(d => d.IsHideForUAUC != true);
            query = query.Where(d => !d.IsWFH);
            query = query.Where(x => x.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Rejected);
            query = query.Where(x => x.IsUnsafeCondition == true);
            if (request.StartDate != null)
            {
                var fromDate = request.StartDate.Value.Date;
                query = query.Where(d => d.ObservationDateTime >= fromDate);
            }
            if (request.EndDate != null)
            {
                var toDate = request.EndDate.Value.Date.AddDays(1).AddSeconds(-1);
                query = query.Where(d => d.ObservationDateTime <= toDate);
            }
            switch (request.ReporterType)
            {
                case Constant.UAUCInsight.ReporterType.Staff:
                    query = query.Where(d => d.IsStaff);
                    break;
                case Constant.UAUCInsight.ReporterType.Contractor:
                    query = query.Where(d => !d.IsStaff);
                    break;
            }

            if (request.BuId != null)
            {
                query = query.Where(d => d.BuId == request.BuId);
            }
            if (request.OpuLeafIds.Any())
            {
                query = query.Where(d => request.OpuLeafIds.Contains(d.OpuId));
            }
            if (request.OpuId != null)
            {
                query = query.Where(d => d.OpuId == request.OpuId);
            }
            if (request.LocationId != null)
            {
                if (request.LocationLeafIds.Any())
                    query = query.Where(d => d.LocationId == request.LocationId || request.LocationLeafIds.Contains(d.LocationId.Value));
                else
                    query = query.Where(d => d.LocationId == request.LocationId);
            }
            if (!string.IsNullOrEmpty(request.CompanyOid))
            {
                query = query.Where(x => x.CompanyOid == request.CompanyOid);
            }
            if (request.SubDepartmentId.HasValue)
            {
                query = query.Where(x => x.SubDepartmentId == request.SubDepartmentId.Value);
            }

            #endregion

            var groupItems = query.GroupBy(d => d.UniquelyRejected)
                .Select(grp => new
                {
                    UniquelyRejected = grp.Key,
                    Count = grp.Count()
                })
                .ToList();

            var result = new RejectedUnsafeConditionViewModel();
            result.Items = new List<RejectedUnsafeConditionModel>
            {
                new RejectedUnsafeConditionModel
                {
                    Name = Constant.UAUCInsight.RejectedUnsafeCondition.UniquelyRejectedReport,
                    Value = groupItems.Where(d => d.UniquelyRejected == 1).Sum(d => d.Count),
                    Color = Constant.UAUCInsight.RejectedUnsafeConditionColor.UniquelyRejectedReport
                },
                new RejectedUnsafeConditionModel
                {
                    Name = Constant.UAUCInsight.RejectedUnsafeCondition.RejectedSimilarToApprovedReports,
                    Value = groupItems.Where(d => d.UniquelyRejected != 1).Sum(d => d.Count),
                    Color = Constant.UAUCInsight.RejectedUnsafeConditionColor.RejectedSimilarToApprovedReports
                }
            };

            //#region Fake Data
            //var items = new List<RejectedUnsafeConditionModel>
            //{
            //    new RejectedUnsafeConditionModel
            //    {
            //        Name = "Uniquely Rejected Report",
            //        Value = 0,
            //        Color = "#00A19C"
            //    },
            //    new RejectedUnsafeConditionModel
            //    {
            //        Name = "Rejected Similar to Approved Reports",
            //        Value = 79,
            //        Color = "#CFCADE"
            //    }
            //};

            //var result = new RejectedUnsafeConditionViewModel
            //{
            //    Items = items
            //};
            //#endregion

            return result;
        }
    }
}