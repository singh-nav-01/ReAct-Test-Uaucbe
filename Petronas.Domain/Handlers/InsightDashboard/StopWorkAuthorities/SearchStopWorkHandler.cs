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
    public class SearchStopWorkHandler : BaseInsightDashboardHandler, ICommandHandler<SearchStopWorkCommand, PaginatedResult<StopWorkItemViewModel>>
    {
        public SearchStopWorkHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<PaginatedResult<StopWorkItemViewModel>> ExecuteAsync(SearchStopWorkCommand request)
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
                    ParentChecklistNames = d.ParentChecklistNames,
                    IsUnsafeAct = d.IsUnsafeAct,
                    IsUnsafeCondition = d.IsUnsafeCondition,
                    IsSafeAct = d.IsSafeAct,
                    StopWork = d.StopWork,
                    LevelId = d.LevelId,
                    SwaCategoryId = d.MDSWACategoryId,
                    PtwRelated = d.PtwRelated,

                    // Add by QuyetNK1
                    Level = d.Level.Name,
                    SwaCategory = d.SWACategory.Name,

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
            query = query.Where(d => d.StopWork == true);
            //query = query.Where(d => d.SwaCategoryId != null);
            if (request.LevelId != null)
                query = query.Where(d => d.LevelId == request.LevelId);
            if (request.SwaCategoryId != null)
                query = query.Where(d => d.SwaCategoryId == request.SwaCategoryId);
            if (request.PtwRelated != null)
                query = query.Where(d => d.PtwRelated == request.PtwRelated);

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

            query = ApplySearchFilter(query, request);

            // Select
            var q = query.Select(d => new StopWorkItemViewModel()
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
                Action = d.CorrectionImmediateAction,
                // add by QuyetNK1
                Level = d.Level,
                SWACategory = d.SwaCategory,
                PtwRelated = d.PtwRelated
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

            return new PaginatedResult<StopWorkItemViewModel>(pageIndex, pageSize, totalCount, listItems);
        }
    }
}
