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
    public class SearchPendingForEndorsementByPIHandler : BaseInsightDashboardHandler, ICommandHandler<SearchPendingForEndorsementByPICommand, PaginatedResult<PendingForEndorsementByPIItemViewModel>>
    {
        public SearchPendingForEndorsementByPIHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<PaginatedResult<PendingForEndorsementByPIItemViewModel>> ExecuteAsync(SearchPendingForEndorsementByPICommand request)
        {
            var pageIndex = request.PageNumber;
            var pageSize = request.PageSize;

            await this.UpdateHierachyToRequestAsync(request);

            #region Query
            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightSearchDto()
                {
                    Id = d.Id,
                    ReportNo = d.ReportNo,
                    ObservationDateTime = d.ObservationDateTime,
                    SubmittedDate = d.SubmittedDate,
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
                    SwaCategoryId = d.MDSWACategoryId,
                    IllnessInjury = d.Analytic.IllnessInjury,
                    FireExplosion = d.Analytic.FireExplosion,
                    Lopc = d.Analytic.Lopc,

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

            switch (request.Category)
            {
                case Constant.UAUCInsight.PendingForEndorsementCategory.SWA:
                    query = query.Where(x => x.SwaCategoryId != null);
                    break;
                case Constant.UAUCInsight.PendingForEndorsementCategory.NON_SWA:
                    query = query.Where(x => x.SwaCategoryId == null);
                    break;
                default:
                    throw new ArgumentException(Constant.ErrorFromServer + "Category should be 'SWA' or 'Non-SWA'");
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
            switch (request.PotentialIncidentCategory)
            {
                case Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury:
                    query = query.Where(d => d.IllnessInjury == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion:
                    query = query.Where(d => d.FireExplosion == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort:
                    query = query.Where(d => d.Lopc == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.Others:
                    query = query.Where(d => d.IllnessInjury != true && d.FireExplosion != true && d.Lopc != true);
                    break;
            }

            var resultQuery = query.Select(d => new PendingForEndorsementByPIItemViewModel()
            {
                ReferenceNo = d.ReportNo,
                Date = d.ObservationDateTime,
                SubmittedDate = d.SubmittedDate,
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
                resultQuery = resultQuery.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }
            else
            {
                resultQuery = resultQuery.OrderByDescending(o => o.Date);
            }

            var totalCount = query.Count();
            var listItems = resultQuery.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            #endregion

            #region Fake Data
            //var totalCount = 127;
            //var item = new PendingForEndorsementByPotentialIncidentItemViewModel()
            //{
            //    Action = "test integration uhse to uauc 150",
            //    Category = "BIOLOGICAL HAZARD",
            //    Date = DateTime.Parse("2020-05-15T15:38:00"),
            //    Observation = "test integration uhse to uauc 1505",
            //    Observer = new ObserverViewModel()
            //    {
            //        Name = "TenantAdministrator",
            //        Organization =  "Petronas"
            //    },
            //    PendingDay= 23,
            //    ReferenceNo =  "UAUC/SKO/2020/0090",
            //    Site = "D35"
            //};

            //var items = new List<PendingForEndorsementByPotentialIncidentItemViewModel>();
            //items.Add(item);
            //items.Add(item);
            //items.Add(item);

            #endregion
            return new PaginatedResult<PendingForEndorsementByPIItemViewModel>(pageIndex, pageSize, totalCount, listItems);
        }
    }
}
