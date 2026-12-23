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
    public class SearchNearRepeatDuplicateHandler : BaseInsightDashboardHandler, ICommandHandler<SearchNearRepeatDuplicateCommand, PaginatedResult<NearRepeatDuplicateItemViewModel>>
    {
        public SearchNearRepeatDuplicateHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<PaginatedResult<NearRepeatDuplicateItemViewModel>> ExecuteAsync(SearchNearRepeatDuplicateCommand request)
        {
            var pageIndex = request.PageNumber;
            var pageSize = request.PageSize;

            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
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
                    ParentChecklistIds = d.UAUCReportChecklists.Select(cr => cr.ParentChecklistId),
                    ParentChecklistNames = d.ParentChecklistNames,
                    Rid = d.Analytic.Rid,
                    Duplicate = d.Analytic.Duplicate,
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

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                });

            // Filter
            query = query.Where(d => d.IsNearMiss == false);
            query = query.Where(d => d.Rid > 0);
            query = query.Where(d => d.Duplicate == (byte)Model.Enums.UAUCNearRepeatType.Duplicate);

            if (!string.IsNullOrEmpty(request.Observation))
            {
                query = query.Where(d => d.Observation == request.Observation);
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
                default:
                    break;
            }
            switch (request.PotentialIncidentCategory2)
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
                default:
                    break;
            }

            if (request.ParentChecklistName != null)
                query = query.Where(d => d.ParentChecklistNames.Contains(request.ParentChecklistName));

            query = ApplySearchFilter(query, request, false);

            // Select
            var q = query.Select(d => new NearRepeatDuplicateItemViewModel()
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

            //var listItems = new List<NearRepeatDuplicateItemViewModel>();

            //var item = new NearRepeatDuplicateItemViewModel()
            //{
            //    ReferenceNo = "UAUC/PMO/2019/252516",
            //    Date = DateTime.Parse("2020-05-15T15:38:00"),
            //    Site = "Tbcp-a",
            //    Category = "Housekeeping",
            //    Description = "Lorem Ipsum has been the industrys standard",
            //    Observer = new ObserverViewModel()
            //    {
            //        Name = "TenantAdministrator",
            //        Organization = "Petronas"
            //    },
            //    Action = "test integration uhse to uauc 150",
            //};
            //listItems.Add(item);
            //listItems.Add(item);
            //listItems.Add(item);
            //listItems.Add(item);
            //listItems.Add(item);
            #endregion

            return new PaginatedResult<NearRepeatDuplicateItemViewModel>(pageIndex, pageSize, totalCount, listItems);
        }
    }
}
