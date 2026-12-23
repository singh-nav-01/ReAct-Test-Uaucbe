using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.Common;
using Petronas.Domain.ViewModel.UAUC;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class SearchUaucReportHandler : BaseHandler, ICommandHandler<UAUCReportSearchCommand, PaginatedResult<UaucReportViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly PetronasUserManager _userManager;

        public SearchUaucReportHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager, PetronasUserManager userManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public async Task<PaginatedResult<UaucReportViewModel>> ExecuteAsync(UAUCReportSearchCommand request)
        {
            var searchEnterprisePDT = CommonHelper.GetAppSettingBooleanValue(Constant.Configuration.SearchEnterprisePDT);
            var opuId = _signInManager.ListSelectedOpuIds;
            if ((opuId.Contains(new Guid("546c7998-0d38-4181-8460-dc9600fc8e7f"))
                || opuId.Contains(new Guid("5f34049c-a276-4fe8-9cf0-0ce3dd91a2c4")))
                && !opuId.Contains(new Guid("d435e517-bdd7-4e3e-9db6-783fd008f480")))
            {
                opuId.Add(new Guid("d435e517-bdd7-4e3e-9db6-783fd008f480"));
            }

            var currentOpuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();
            var pageIndex = request.PageNumber;
            var userQuery = unitOfWork.UserRepository.GetQuery(true);
            var currentUserId = _signInManager.CurrentUserId;
            var isInRoleSystemAdmin = await _userManager.IsInRoleAsync(currentUserId, Constant.UserRole.SystemAdministrator);

            var query = await ApplyFilter(request);
            //if (searchEnterprisePDT)
            //{
            //    query = query.Where(c => opuId.Contains(c.MDEnterpriseId) || (c.MDEnterprisePdtId == currentOpuId) || opuId.Contains(c.MDEnterprisePdtId.Value));
            //}
            //else
            //{
            //    query = query.Where(c => opuId.Contains(c.MDEnterpriseId));
            //}
            var joinedQuery = from q in query
                              join u in userQuery on q.ReporterId equals u.Id into temp
                              from u in temp.DefaultIfEmpty()
                              select new UaucReportViewModel()
                              {
                                  Id = q.Id,
                                  Observation = q.Observation,
                                  uaucReference = q.ReportNo,
                                  HazardClassification = q.HazardClassification,
                                  Reporter = u != null ? u.DisplayName != null ? u.DisplayName : u.UserName : q.Reporter,
                                  IsSafeAct = q.IsSafeAct,
                                  IsUnsafeCondition = q.IsUnsafeCondition,
                                  IsUnsafeAct = q.IsUnsafeAct,
                                  IsWFH = q.IsWFH,
                                  IsNearMiss = q.IsNearMiss,
                                  Department = q.Department,
                                  SponsoringDepartmentId = q.SponsoringDepartmentId,
                                  CompanyOid = q.CompanyOid,
                                  ObservationDateTime = q.ObservationDateTime,
                                  SubmittedDate = q.SubmittedDate,
                                  Status = q.Status,
                                  Checklist = q.UAUCReportChecklists.Select(cr => cr.Checklist.Name),
                                  CanDelete = (currentUserId == q.InsertedById || isInRoleSystemAdmin)
                                              && q.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Draft,
                                  ReportNo = q.ReportNo,
                                  IsProcessSafety = q.IsProcessSafety,
                                  LocationId = q.LocationId,
                                  LocationName = q.Location.Name,
                                  HazardDescription = q.HazardDescription,
                                  CorrectionImmediateAction = q.CorrectionImmediateAction,
                                  EndorserUserId = q.EndorserUserId,
                                  StopWork = q.StopWork,
                                  StopWorkValue = q.StopWork.HasValue ? (q.StopWork.Value ? "Yes" : "No") : string.Empty,
                                  InsertedAt = q.InsertedAt,
                                  InsertedById = q.InsertedById,
                                  IsClosed = q.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Closed,
                                  IsEndorsed = q.Status != Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingEndorsement,
                                  IsFromMobile = q.IsFromMobile,
                                  IsOfflineMode = q.IsOfflineMode,
                                  IsStaff = q.IsStaff,
                                  LocationPdtId = q.LocationPdtId,
                                  SubDepartmentId = q.SubDepartmentId,
                                  IsNearRepeat = q.IsNearRepeat,
                                  IsResolveMySelf = q.IsResolveMySelf,
                                  IsGeneratedByPublicForm = q.IsGeneratedByPublicForm
                              };

            #region filter
            //filter
            if (!string.IsNullOrEmpty(request.Reporter))
            {
                var lstjoinedQueryId = joinedQuery.Select(j => j.Id);
                var lstFilterOtherReporterIds = await unitOfWork.UAUCReportOtherObserverRepository.GetQuery(c => lstjoinedQueryId.Contains(c.UAUCReportId)
                    && c.DisplayName.Contains(request.Reporter))
                    .Select(l => l.UAUCReportId)
                    .ToListAsync();

                joinedQuery = joinedQuery.Where(c => c.Reporter.Contains(request.Reporter)
                    || (lstFilterOtherReporterIds.Any() && lstFilterOtherReporterIds.Contains(c.Id)));
            }

            if (!string.IsNullOrEmpty(request.uaucReference))
                joinedQuery = joinedQuery.Where(c => c.uaucReference.Contains(request.uaucReference));

            if (!string.IsNullOrEmpty(request.CorrectionImmediateAction))
                joinedQuery = joinedQuery.Where(c => c.CorrectionImmediateAction.Contains(request.CorrectionImmediateAction));

            if (!string.IsNullOrEmpty(request.Observation))
                joinedQuery = joinedQuery.Where(c => c.Observation.Contains(request.Observation));

            var lstOpenStatus = new List<string>
                    {
                        Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Draft,
                        Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Reverted,
                        Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingEndorsement,
                        Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Endorsed,
                        Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingForApproval,
                        Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Approved
                    };

            if (!request.EndorserOnly.HasValue && !string.IsNullOrEmpty(request.ReportStatus))
            {
                if (request.ReportStatus.Equals(Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Open))
                {
                    joinedQuery = joinedQuery.Where(c => lstOpenStatus.Contains(c.Status));
                }
                else if (request.ReportStatus ==
                         Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingActionItemAssignment)
                {
                    var actionItemQuery = unitOfWork.ActionItemRepository.GetQuery();
                    joinedQuery = joinedQuery.Where(t =>
                        t.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Approved ||
                        t.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Endorsed);
                    joinedQuery = from u in joinedQuery
                                  from a in actionItemQuery.Where(a => a.UAUCReportId == u.Id).DefaultIfEmpty()
                                  where a == null
                                  select u;
                }
                else
                    joinedQuery = joinedQuery.Where(c => c.Status.Equals(request.ReportStatus));
            }

            if (request.ListStatus != null && request.ListStatus.Any())
            {
                if (request.ListStatus.Contains(Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Open))
                {
                    request.ListStatus.AddRange(lstOpenStatus);
                    request.ListStatus = request.ListStatus.Distinct().ToList();
                }
                joinedQuery = joinedQuery.Where(c => request.ListStatus.Contains(c.Status));
            }

            if (request.EndorserOnly == true)
            {
                joinedQuery = joinedQuery.Where(c => c.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingEndorsement
                    || c.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Endorsed
                    || c.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingForApproval
                    || c.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Approved);
                joinedQuery = joinedQuery.Where(c => c.EndorserUserId == _signInManager.CurrentUserId);
            }

            if (!string.IsNullOrEmpty(request.HazardClassificationId))
            {
                if (request.HazardClassificationId.Equals(Constant.UAUC.HazardClassification.SafeObservation))
                    request.HazardClassificationId = Constant.UAUC.HazardClassification.SafeAct;

                switch (request.HazardClassificationId)
                {
                    case Constant.UAUC.HazardClassification.SafeAct:
                        joinedQuery = joinedQuery.Where(c => c.IsSafeAct);
                        break;
                    case Constant.UAUC.HazardClassification.UnsafeAct:
                        joinedQuery = joinedQuery.Where(c => c.IsUnsafeAct);
                        break;
                    case Constant.UAUC.HazardClassification.WorkFromHome:
                        joinedQuery = joinedQuery.Where(c => c.IsWFH);
                        break;
                    case Constant.UAUC.HazardClassification.UnsafeCondition:
                        joinedQuery = joinedQuery.Where(c => c.IsUnsafeCondition);
                        break;
                    case Constant.UAUC.HazardClassification.NearMiss:
                        joinedQuery = joinedQuery.Where(c => c.IsNearMiss);
                        break;
                }
            }

            if (request.SponsoringDepartmentId.Any())
                joinedQuery = joinedQuery.Where(c => request.SponsoringDepartmentId.Contains(c.SponsoringDepartmentId.Value));

            if (request.CompanyOids.Any())
                joinedQuery = joinedQuery.Where(c => request.CompanyOids.Contains(c.CompanyOid));

            if (request.DepartmentId.HasValue)
            {
                var department = await unitOfWork.MDLocationRepository.GetQueryById(request.DepartmentId.Value).Select(d => d.Name).FirstOrDefaultAsync();
                joinedQuery = joinedQuery.Where(c => c.Department == department);
            }

            if (request.ProcessSafety.HasValue)
                joinedQuery = joinedQuery.Where(c => c.IsProcessSafety == request.ProcessSafety);

            switch (request.ReporterType)
            {
                case Constant.UAUCInsight.ReporterType.Staff:
                    joinedQuery = joinedQuery.Where(d => d.IsStaff);
                    break;
                case Constant.UAUCInsight.ReporterType.Contractor:
                    joinedQuery = joinedQuery.Where(d => !d.IsStaff);
                    break;
            }

            if (request.StopWork.HasValue)
                joinedQuery = joinedQuery.Where(c => c.StopWork == request.StopWork);

            if (request.LocationIds != null && request.LocationIds.Any())
                joinedQuery = joinedQuery.Where(c => request.LocationIds.Contains(c.LocationId.Value) || request.LocationIds.Contains(c.LocationPdtId.Value));

            if (request.LocationPdtIds != null && request.LocationPdtIds.Any())
                joinedQuery = joinedQuery.Where(c => request.LocationPdtIds.Contains(c.LocationPdtId.Value));

            if (request.FromDate.HasValue)
                joinedQuery = joinedQuery.Where(x => x.ObservationDateTime >= request.FromDate.Value);

            if (request.ToDate.HasValue)
            {
                request.ToDate = DateTimeHelper.CombineDateAndTimeToDateTime(request.ToDate.Value.ToString("MM/dd/yyyy"), Constant.TimeEndDate);
                joinedQuery = joinedQuery.Where(x => x.ObservationDateTime <= request.ToDate);
            }

            if (request.InsertedById.HasValue)
                joinedQuery = joinedQuery.Where(x => x.InsertedById == request.InsertedById);

            if (request.SubDepartmentIds != null && request.SubDepartmentIds.Any())
            {
                joinedQuery = joinedQuery.Where(x => request.SubDepartmentIds.Contains(x.SubDepartmentId.Value));
            }

            if (request.IsNearRepeat.HasValue)
            {
                if (request.IsNearRepeat.Value)
                {
                    joinedQuery = joinedQuery.Where(t =>
                        t.IsNearRepeat.HasValue && t.IsNearRepeat.Value);
                }
                else
                {
                    joinedQuery = joinedQuery.Where(t =>
                        !t.IsNearRepeat.HasValue || !t.IsNearRepeat.Value);
                }
            }

            if (request.ActionItemStatuses != null && request.ActionItemStatuses.Any())
            {
                var actionItemQuery =
                    unitOfWork.ActionItemRepository.GetQuery(t => request.ActionItemStatuses.Contains(t.Status)).Select(t => t.UAUCReportId);

                joinedQuery = joinedQuery.Join(actionItemQuery, u => u.Id, a => a, (u, a) => u);

            }

            if (request.IsResolveMySelf.HasValue)
            {
                joinedQuery = joinedQuery.Where(x => x.IsResolveMySelf.HasValue && x.IsResolveMySelf.Value == request.IsResolveMySelf.Value);
            }

            switch (request.ReportChannel)
            {
                case Constant.UAUC.ReportChannel.Web:
                    joinedQuery = joinedQuery.Where(x => (!x.IsGeneratedByPublicForm.HasValue || !x.IsGeneratedByPublicForm.Value)
                                                         && (!x.IsFromMobile.HasValue || !x.IsFromMobile.Value));
                    break;
                case Constant.UAUC.ReportChannel.MobileApp:
                    joinedQuery = joinedQuery.Where(x => x.IsFromMobile.HasValue && x.IsFromMobile.Value);
                    break;
                case Constant.UAUC.ReportChannel.PublicForm:
                    joinedQuery = joinedQuery.Where(x => x.IsGeneratedByPublicForm.HasValue && x.IsGeneratedByPublicForm.Value);
                    break;
            }

            #endregion
            //Order
            if (string.IsNullOrEmpty(request.OrderBy))
                joinedQuery = request.EndorserOnly.HasValue && request.EndorserOnly.Value
                    ? joinedQuery.OrderBy(t => t.IsNearRepeat).ThenBy(t => t.LocationName).ThenByDescending(o => o.ObservationDateTime)
                    : joinedQuery.OrderByDescending(o => o.InsertedAt);
            else
                joinedQuery = joinedQuery.OrderByExtensition(request.OrderBy, request.OrderDirection);

            var result = await joinedQuery.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            var listUaucIds = result.Select(c => c.Id);
            var listEndorsersIds = result.Select(c => c.EndorserUserId);
            var endorsersDic = await userQuery.Where(x => listEndorsersIds.Contains(x.Id))
                .Select(t => new
                {
                    t.Id,
                    t.DisplayName
                })
                .ToDictionaryAsync(x => x.Id, x => x.DisplayName);
            var lstActionItems = await unitOfWork.ActionItemRepository.GetQuery(t => listUaucIds.Contains(t.UAUCReportId))
                .Select(t => new { t.UAUCReportId, t.Status }).ToListAsync();

            var wfHistoryDatas = await unitOfWork.WorkflowHistoryRepository.GetQuery(x => listUaucIds.Contains(x.RecordId))
                .Select(t => new
                {
                    t.RecordId,
                    t.Remark,
                    t.InsertedAt
                })
                .ToListAsync();

            var wlhDic = wfHistoryDatas.GroupBy(x => x.RecordId)
                .Select(t => t.OrderByDescending(x => x.InsertedAt).FirstOrDefault())
                .ToDictionary(x => x.RecordId, x => x.Remark);

            //select list other endorser of uauc
            var queryOtherEndorser = unitOfWork.UAUCReportOtherEndorserRepository.GetQuery(c => listUaucIds.Contains(c.UAUCReportId));
            var joinedQueryOtherEndorser = from q in queryOtherEndorser
                                           join u in userQuery on q.UserId equals u.Id
                                           select new
                                           {
                                               DisplayName = u.DisplayName,
                                               UserId = u.Id,
                                               UAUCReportId = q.UAUCReportId
                                           };

            var lstOtherEndorsers = await joinedQueryOtherEndorser.ToListAsync();
            foreach (var item in result)
            {
                item.OtherEndorser = lstOtherEndorsers.Where(c => c.UAUCReportId == item.Id)
                    .Select(c => new KeyValueViewModel
                    {
                        IdGuid = c.UserId,
                        Name = c.DisplayName,
                        Id = c.UserId.ToString()
                    })
                    .ToList();

                item.Remark = wlhDic.Where(x => x.Key == item.Id)
                                    .Select(x => x.Value)
                                    .FirstOrDefault();
                item.EndorserUserName = endorsersDic.Where(x => x.Key == item.EndorserUserId)
                                                    .Select(x => x.Value)
                                                    .FirstOrDefault();
                item.ActionItemStatuses =
                    lstActionItems.Where(t => t.UAUCReportId == item.Id).Select(t => t.Status).ToList();
            }

            // select list other observer of uauc
            var otherObserverObjs = await unitOfWork.UAUCReportOtherObserverRepository.GetQuery(c => listUaucIds.Contains(c.UAUCReportId))
                .OrderBy(d => d.InsertedAt)
                .Select(q => new
                {
                    DisplayName = q.DisplayName,
                    UAUCReportId = q.UAUCReportId
                })
                .ToListAsync();

            var lstExistingActionItems = await unitOfWork.FindingRepository
                .GetQuery(t => listUaucIds.Contains(t.UAUCReportId)).Select(t => t.UAUCReportId).ToListAsync();

            foreach (var itemObserver in result)
            {
                itemObserver.OtherObserver = otherObserverObjs.Where(c => c.UAUCReportId == itemObserver.Id)
                    .Select(c => new UaucOtherObserver
                    {
                        DisplayName = c.DisplayName,
                    })
                    .ToList();

                itemObserver.IsAbleToClose =
                    itemObserver.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Endorsed &&
                    !lstExistingActionItems.Contains(itemObserver.Id);
            }

            var totalCount = await joinedQuery.CountAsync();
            return new PaginatedResult<UaucReportViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }

        private async Task<IQueryable<UAUCReport>> ApplyFilter(UAUCReportSearchCommand request)
        {
            var enterpriseId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var query = unitOfWork.UAUCReportRepository.GetQueryAsNoTracking();
            query = query.Where(t => !string.IsNullOrEmpty(t.Status) && t.ObservationDateTime.HasValue && t.Location.IsHideForUAUC != true);

            var type = unitOfWork.MDEnterpriseRepository.GetQuery(t => t.Id == enterpriseId).Select(t => t.EnterpriseType.Name).FirstOrDefault();
            if (type == Constant.EnterpriseType.BusinessUnit)
            {
                query = query.Where(t => t.BuId == enterpriseId || t.BuPdtId == enterpriseId);
            }
            else if (type == Constant.EnterpriseType.SubBusinessUnit)
            {
                var opuIds = EnterpriseHelper.GetListEnterpriseIdByEnterpriseIdParent(unitOfWork, enterpriseId);

                if ((opuIds.Contains(new Guid("546c7998-0d38-4181-8460-dc9600fc8e7f"))
                || opuIds.Contains(new Guid("5f34049c-a276-4fe8-9cf0-0ce3dd91a2c4")))
                && !opuIds.Contains(new Guid("d435e517-bdd7-4e3e-9db6-783fd008f480")))
                {
                    opuIds.Add(new Guid("d435e517-bdd7-4e3e-9db6-783fd008f480"));
                }

                query = query.Where(t => opuIds.Contains(t.MDEnterpriseId) || opuIds.Contains(t.MDEnterprisePdtId.Value));
            }
            else if (type == Constant.EnterpriseType.OPU)
            {
                query = query.Where(t => t.MDEnterpriseId == enterpriseId || t.MDEnterprisePdtId == enterpriseId);
            }
            return query;
        }
    }
}
