using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class SearchIssuesInSafeObservationHandler : BaseInsightDashboardHandler, ICommandHandler<SearchIssuesInSafeObservationCommand, PaginatedResult<IssuesInSafeObservationItemViewModel>>
    {
        public SearchIssuesInSafeObservationHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<PaginatedResult<IssuesInSafeObservationItemViewModel>> ExecuteAsync(SearchIssuesInSafeObservationCommand request)
        {
            var pageIndex = request.PageNumber;
            var pageSize = request.PageSize;

            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery(x => x.AnalyticSafe.Id != null)
                .Select(d => new UAUCInsightSearchDto()
                {
                    Id = d.Id,
                    ReportNo = d.ReportNo,
                    ObservationDateTime = d.ObservationDateTime,
                    Site = d.Location.Name,
                    Observation = d.Observation,
                    TypeOfSubmission = d.TypeOfSubmission,
                    ObserverInsertedBy = new ObserverViewModel()
                    {
                        UserId = d.InsertedById,
                        Name = d.InsertedBy.DisplayName,
                        HasImage = d.InsertedBy.ThumbnailPhoto != null,
                    },
                    ObserverReporterId = d.ReporterId != null ?
                        new ObserverViewModel()
                        {
                            UserId = d.ReporterId.Value,
                            Name = d.ReporterUser.DisplayName,
                            HasImage = d.ReporterUser.ThumbnailPhoto != null,
                        } : null,
                    ObserverReporter = new ObserverViewModel()
                    {
                        UserId = Guid.Empty,
                        Name = d.Reporter,
                        HasImage = false,
                    },
                    CorrectionImmediateAction = d.CorrectionImmediateAction,
                    ParentChecklistNames = d.ParentChecklistNames,

                    // Addition Fields
                    Status = d.Status,
                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                    IsStaff = d.IsStaff,
                    LocationId = d.LocationId,
                    OpuId = d.MDEnterpriseId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,
                    AnalyticSafe = d.AnalyticSafe,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                });

            // Filter
            query = ApplySearchFilter(query, request);

            if (request.IssueName != null)
            {
                query = query.Where(d => d.AnalyticSafe.Act1 == request.IssueName
                    || d.AnalyticSafe.Act2 == request.IssueName
                    || d.AnalyticSafe.Act3 == request.IssueName
                    || d.AnalyticSafe.Act4 == request.IssueName
                    || d.AnalyticSafe.Act5 == request.IssueName
                    || d.AnalyticSafe.Act6 == request.IssueName
                    || d.AnalyticSafe.Act7 == request.IssueName
                    || d.AnalyticSafe.Act8 == request.IssueName
                    || d.AnalyticSafe.Act9 == request.IssueName
                    || d.AnalyticSafe.Act10 == request.IssueName);
            }

            #region Filter by tab name

            switch (request.TabName)
            {
                case Constant.UAUCInsight.TabName.CORPORATION:
                case Constant.UAUCInsight.TabName.BU:
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    if (request.SubBuId != null)
                        query = query.Where(d => d.OpuId == request.ChildLocationId
                                               || (d.OpuId.HasValue && request.ChildLocationLeafIds.Contains(d.OpuId.Value)));
                    else
                        query = query.Where(d => d.LocationId == request.ChildLocationId || request.ChildLocationLeafIds.Contains(d.LocationId.Value));
                    break;
            }

            #endregion

            // Select
            var q = query.Select(d => new IssuesInSafeObservationItemViewModel
            {
                ReferenceNo = d.ReportNo,
                Date = d.ObservationDateTime,
                Site = d.Site,
                ParentChecklistNames = d.ParentChecklistNames,
                Observation = d.Observation,
                TypeOfSubmission = d.TypeOfSubmission,
                ObserverInsertedBy = d.ObserverInsertedBy,
                ObserverReporterId = d.ObserverReporterId,
                ObserverReporter = d.ObserverReporter,
                Action = d.CorrectionImmediateAction
            });

            // Order
            if (!string.IsNullOrEmpty(request.OrderBy))
            {
                q = q.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }
            else
            {
                q = q.OrderByDescending(o => o.Date);
            }

            var totalCount = query.Count();
            var listItems = q.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            #region Fake Data
            //var totalCount = 796;

            //var items = new List<IssuesInSafeObservationItemViewModel>();

            //var item = new IssuesInSafeObservationItemViewModel()
            //{
            //    ReferenceNo = "UAUC/PMO/2019/252516",
            //    Date = DateTime.Parse("2020-05-15T15:38:00"),
            //    Site = "Tbcp-a",
            //    Category = "Housekeeping",
            //    Description = "Lorem Ipsum has been the industrys standard",
            //    //Observer = new ObserverViewModel()
            //    //{
            //    //    Name = "TenantAdministrator",
            //    //    Organization = "Petronas"
            //    //},
            //    Action = "test integration uhse to uauc 150",
            //};
            //items.Add(item);
            #endregion

            return new PaginatedResult<IssuesInSafeObservationItemViewModel>(pageIndex, pageSize, totalCount, listItems);
        }
    }
}
