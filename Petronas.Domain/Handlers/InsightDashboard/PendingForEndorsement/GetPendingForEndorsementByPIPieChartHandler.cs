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
    public class GetPendingForEndorsementByPIPieChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetPendingForEndorsementByPIPieChartCommand, GetPendingForEndorsementByPIPieChartViewModel>
    {
        public GetPendingForEndorsementByPIPieChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<GetPendingForEndorsementByPIPieChartViewModel> ExecuteAsync(GetPendingForEndorsementByPIPieChartCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightSearchDto()
                {
                    ObservationDateTime = d.ObservationDateTime,
                    SwaCategoryId = d.MDSWACategoryId,

                    // Addition Fields
                    Status = d.Status,
                    LocationId = d.LocationId,
                    OpuId = d.MDEnterpriseId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,
                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                    IsStaff = d.IsStaff,
                    IsNearMiss = d.IsNearMiss,
                });

            // Filter
            query = query.Where(d => d.IsNearMiss == false);
            query = query.Where(d => d.IsHideForUAUC != true);
            query = query.Where(d => !d.IsWFH);
            query = query.Where(x => x.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingEndorsement
            || x.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingForApproval);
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
                query = query.Where(d => d.BuId == request.BuId || d.BuPdtId == request.BuId);
            }
            if (request.OpuLeafIds.Any())
            {
                query = query.Where(d => (d.OpuId.HasValue && request.OpuLeafIds.Contains(d.OpuId.Value))
                                        || request.OpuLeafIds.Contains(d.OpuPdtId.Value));
            }
            if (request.OpuId != null)
            {
                query = query.Where(d => d.OpuId == request.OpuId || d.OpuPdtId == request.OpuId);
            }
            if (request.LocationId != null)
            {
                if (request.LocationLeafIds.Any())
                {
                    var locationLeafIds = request.LocationLeafIds;
                    if (request.LocationId != null)
                        locationLeafIds.Add(request.LocationId.Value);
                    query = query.Where(d => locationLeafIds.Contains(d.LocationId.Value) || locationLeafIds.Contains(d.LocationPdtId.Value));
                }
                else
                    query = query.Where(d => d.LocationId == request.LocationId || d.LocationPdtId == request.LocationId);
            }

            var groupItems = query.GroupBy(d => d.SwaCategoryId != null)
                .Select(grp => new
                {
                    HasCategory = grp.Key,
                    Count = grp.Count()
                })
                .ToList();

            var items = new List<GetPendingForEndorsementByPIPieChartItem>
            {
                new GetPendingForEndorsementByPIPieChartItem
                {
                    Name = Constant.UAUCInsight.PendingForEndorsementCategory.SWA,
                    Value = groupItems.Where(d => d.HasCategory).Sum(d => d.Count),
                    Color = Constant.UAUCInsight.PendingForEndorsementCategoryColor.SWA
                },
                new GetPendingForEndorsementByPIPieChartItem
                {
                    Name = Constant.UAUCInsight.PendingForEndorsementCategory.NON_SWA,
                    Value = groupItems.Where(d => !d.HasCategory).Sum(d => d.Count),
                    Color = Constant.UAUCInsight.PendingForEndorsementCategoryColor.NON_SWA
                }
            };

            var result = new GetPendingForEndorsementByPIPieChartViewModel
            {
                Items = items
            };

            return result;
        }
    }
}