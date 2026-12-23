using ClosedXML.Excel;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Core.Helpers.CustomAttributes;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.StatisticDashboard;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel.Common;
using Petronas.Domain.ViewModel.UAUC;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.StatisticDashboard
{
    public class ExportListActionItemDoughnutHandler : BaseStatisticDashboardHandler, ICommandHandler<GetListActionItemDoughnutCommand, ExportUaucReportStreamViewModel>
    {
        public ExportListActionItemDoughnutHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<ExportUaucReportStreamViewModel> ExecuteAsync(
            GetListActionItemDoughnutCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCStatisticDto()
                {
                    ObservationDateTime = d.ObservationDateTime,
                    ReportId = d.Id,
                    Status = d.Status,
                    IsStaff = d.IsStaff,
                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                    BuId = d.BuId,
                    OpuId = d.MDEnterpriseId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,
                    IsNearMiss = d.IsNearMiss,

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                    IsFromMobile = d.IsFromMobile,
                    IsGeneratedByPublicForm = d.IsGeneratedByPublicForm,
                });

            query = query.Where(x => x.IsNearMiss == false);
            query = this.ApplyFilter(query, request, false);

            var userQuery = unitOfWork.UserRepository.GetQuery(true);
            var uaucQuery = unitOfWork.UAUCReportRepository.GetQuery();

            var actionItemQuery = unitOfWork.ActionItemRepository.GetQuery(act => act.Finding != null &&
                !act.Finding.IsDeleted);

            var lstClosedStatus = new List<string>()
            {
                Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionVerified,
                Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionCancelled,
            };

            DateTime? endDate = null;
            if (request.EndDate.HasValue)
            {
                endDate = request.EndDate.Value.AddDays(1);
            }

            switch (request.Status)
            {
                case Constant.UAUC.DoughnutChartStatus.Overdue:
                    actionItemQuery = actionItemQuery.Where(t =>
                        !lstClosedStatus.Contains(t.Status) && t.DueDate < request.StartDate);
                    break;
                case Constant.UAUC.DoughnutChartStatus.Open:
                    actionItemQuery = actionItemQuery.Where(t =>
                        !lstClosedStatus.Contains(t.Status) && t.DueDate >= request.StartDate &&
                        t.DueDate < endDate);
                    break;
                case Constant.UAUC.DoughnutChartStatus.Closed:
                    actionItemQuery = actionItemQuery.Where(t =>
                        lstClosedStatus.Contains(t.Status) && t.DueDate >= request.StartDate &&
                        t.DueDate < endDate);
                    break;
                default:
                    actionItemQuery = actionItemQuery.Where(t =>
                        (!lstClosedStatus.Contains(t.Status) && t.DueDate < endDate) ||
                        lstClosedStatus.Contains(t.Status) && t.DueDate >= request.StartDate &&
                        t.DueDate < endDate);
                    break;
            }

            var joinedQuery = from a in actionItemQuery
                              join u in query on a.UAUCReportId equals u.ReportId
                              join report in uaucQuery on a.UAUCReportId equals report.Id
                              select new ExportUaucReportFilterModel()
                              {
                                  Id = report.Id,
                                  ReportNo = report.ReportNo,
                                  Observation = report.Observation,
                                  HazardClassification = report.HazardClassification,
                                  Reporter = report.ReporterId != null ? report.ReporterUser.DisplayName : report.Reporter,
                                  EmailReporter = report.ReporterId != null ? report.ReporterUser.Email : string.Empty,
                                  IsSafeAct = report.IsSafeAct,
                                  IsUnsafeCondition = report.IsUnsafeCondition,
                                  IsUnsafeAct = report.IsUnsafeAct,
                                  IsWFH = report.IsWFH,
                                  IsStaff = report.IsStaff,
                                  ExactLocation = report.ExactLocation,
                                  Department = report.Department,
                                  OracleCompanyName = report.OracleCompanyName,
                                  SponsoringDepartmentId = report.SponsoringDepartmentId,
                                  SponsoringDepartment = report.SponsoringDepartment.Name,
                                  ActivityPerformedBy = report.ActivityPerformedBy,
                                  Activity = report.ActivityNames,
                                  ObservationDateTime = report.ObservationDateTime,
                                  SubmittedDate = report.SubmittedDate,
                                  Status = report.Status,
                                  IsProcessSafety = report.IsProcessSafety,
                                  LocationId = report.LocationId,
                                  LocationName = report.Location.Name,
                                  HazardDescription = report.HazardDescription,
                                  CorrectionImmediateAction = report.CorrectionImmediateAction,
                                  EndorserUserName = report.EndorserUser.DisplayName,
                                  EndorserUserId = report.EndorserUserId,
                                  StopWork = report.StopWork,
                                  ActionTaken = report.IsUnsafeAct || report.IsUnsafeCondition ? null : report.ActionTaken,
                                  TypeOfSubmission = report.TypeOfSubmission,
                                  Checklist = report.Checklist,
                                  OtherObservers = report.UAUCReportOtherObservers.OrderBy(oo => oo.InsertedAt)
                                  .Select(oo => new OtherObserverInfoModel()
                                  {
                                      DisplayName = oo.DisplayName,
                                      IsRegisterUser = oo.IsRegisterUser,
                                      Email = oo.User.Email
                                  }),

                                  InsertedAt = report.InsertedAt,
                                  ClosureRemark = report.ClosureRemark,
                                  SubDepartmentId = report.SubDepartmentId,
                                  SubDepartment = report.SubDepartment.Name,
                                  ParentChecklistNames = report.ParentChecklistNames,
                                  Company = report.Company,
                                  IsFromMobile = report.IsFromMobile,
                                  IsGeneratedByPublicForm = report.IsGeneratedByPublicForm
                              };



            if (string.IsNullOrEmpty(request.OrderBy))
            {
                joinedQuery = joinedQuery.OrderByDescending(o => o.InsertedAt);
            }
            else
            {
                joinedQuery = joinedQuery.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }

            var lstResults = await joinedQuery.ToListAsync();

            await this.MapParentLocationNameAsync(_signInManager.ListSelectedOpuIds, lstResults);
            this.MapActivity(lstResults);
            this.MapChecklist(lstResults);
            await MapActionItem(lstResults, actionItemQuery);

            var listExcelModel = lstResults.Select(d => new ExportUaucReportModel()
            {
                Id = d.Id,
                ReportNo = d.ReportNo,
                TypeOfSubmission = d.TypeOfSubmission,
                Observation = d.Observation,
                HazardClassification = d.HazardClassification,
                HazardDescription = d.HazardDescription,
                StopWork = d.StopWork,
                Reporter = d.Reporter,
                EmailReporter = d.EmailReporter,
                Department = d.Department,
                OracleCompanyName = d.OracleCompanyName,
                SponsoringDepartment = d.SponsoringDepartment,
                CorrectionImmediateAction = d.CorrectionImmediateAction,
                ActionTaken = d.ActionTaken,
                ActivityPerformedBy = d.ActivityPerformedBy,
                Activity = d.Activity,
                ObservationDateTime = d.ObservationDateTime,
                SubmittedDate = d.SubmittedDate,
                ParentLocation = d.ParentLocation,
                LocationName = d.LocationName,
                ExactLocation = d.ExactLocation,
                Status = d.Status,
                EndorserUserName = d.EndorserUserName,
                OtherObservers = d.OtherObservers,
                Checklists = d.Checklists,
                SubDepartment = d.SubDepartment,
                ActionItemId = d.ActionItemId,
                ActionItemDescription = d.ActionItemDescription,
                ActionItemDueDate = d.ActionItemDueDate,
                ActionItemParty = d.ActionItemParty,
                ActionItemStatus = d.ActionItemStatus,
                ActionItemVerifier = d.ActionItemVerifier,
                ParentChecklists = d.ParentChecklists,
                ClosureRemark = d.ClosureRemark,
                Company = d.Company,
                ReportingChannel = UaucFunctionHelper.GetReportChannel(d.IsGeneratedByPublicForm, d.IsFromMobile)
            })
            .ToList();

            var reportByRefNoDt = CommonHelper.ConvertListToDataTableWithPosition(listExcelModel, typeof(ExcelHeaderAttribute));
            reportByRefNoDt.TableName = "Report by Reference No.";

            var lstOpuIds = _signInManager.ListSelectedOpuIds;

            var result = new ExportUaucReportStreamViewModel();
            result.FileName = $"UAUC_Report_{DateTime.Today.ToString("dd MMM yyyy")}.xlsx";
            result.FileStream = new MemoryStream();
            using (var excelWorkbook = new XLWorkbook())
            {
                excelWorkbook.Worksheets.Add(reportByRefNoDt, reportByRefNoDt.TableName);
                excelWorkbook.SaveAs(result.FileStream);
                result.FileStream.Position = 0;
            }

            return result;
        }

        private void MapChecklist(List<ExportUaucReportFilterModel> listReports)
        {
            //var timerMapChecklist = new Stopwatch();
            //timerMapChecklist.Start();
            foreach (var report in listReports)
            {
                if (!string.IsNullOrEmpty(report.Checklist))
                    report.Checklists = report.Checklist.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                if (!string.IsNullOrEmpty(report.ParentChecklistNames))
                    report.ParentChecklists = report.ParentChecklistNames.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries).ToList();
            }
            //timerMapChecklist.Stop();
            //Console.WriteLine($"timerMapChecklist.Elapsed.TotalSeconds = {timerMapChecklist.Elapsed.TotalSeconds}");
        }

        private async Task MapActionItem(List<ExportUaucReportFilterModel> listReports, IQueryable<ActionItem> actionItemQuery)
        {
            var lstUaucIds = listReports.Select(t => t.Id).ToList();

            var lstActionItems = await actionItemQuery.Where(t => lstUaucIds.Contains(t.UAUCReportId)).Select(t => new
            {
                t.ActionDescription,
                t.ActionPartyId,
                t.ActionVerifierId,
                t.RunningNumber,
                t.UAUCReport.ReportNo,
                t.DueDate,
                t.Status,
                t.UAUCReportId
            }).ToListAsync();

            if (lstActionItems.Any())
            {
                var lstUserIds = lstActionItems.Select(t => t.ActionPartyId)
                    .Concat(lstActionItems.Select(t => t.ActionVerifierId)).Where(t => t.HasValue).Distinct();

                var userNames = await unitOfWork.UserRepository.GetQuery(t => lstUserIds.Contains(t.Id)).Select(t => new
                {
                    t.Id,
                    t.DisplayName
                }).ToListAsync();

                lstUaucIds = lstActionItems.Select(t => t.UAUCReportId).ToList();

                var lstFilteredReport = listReports.Where(t => lstUaucIds.Contains(t.Id)).ToList();

                foreach (var report in lstFilteredReport)
                {
                    var lstActionItemByReport = lstActionItems.Where(t => t.UAUCReportId == report.Id).ToList();
                    if (lstActionItemByReport.Any())
                    {
                        report.ActionItemId = string.Join(";" + Environment.NewLine,
                            lstActionItemByReport.Select(t =>
                                string.Format(Constant.UAUC.ReferenceNoFormat.ActionItemNo, t.ReportNo,
                                    t.RunningNumber)));
                        report.ActionItemDescription = string.Join(";" + Environment.NewLine,
                            lstActionItemByReport.Select(t => t.ActionDescription));
                        report.ActionItemStatus = string.Join(";" + Environment.NewLine,
                            lstActionItemByReport.Select(t => t.Status));
                        report.ActionItemDueDate = string.Join(";" + Environment.NewLine,
                            lstActionItemByReport.Select(t => t.DueDate.ToString(Constant.DateFormatExcel)));
                        var lstActionPartyIds = lstActionItemByReport.Where(t => t.ActionPartyId.HasValue)
                            .Select(t => t.ActionPartyId.Value);
                        var lstActionPartyNames = userNames.Where(u => lstActionPartyIds.Contains(u.Id))
                            .Select(u => u.DisplayName);
                        report.ActionItemParty = string.Join(";" + Environment.NewLine,
                            lstActionPartyNames);
                        var lstActionVerifierIds = lstActionItemByReport.Where(t => t.ActionVerifierId.HasValue)
                            .Select(t => t.ActionVerifierId.Value);
                        var lstActionVerifierNames = userNames.Where(u => lstActionVerifierIds.Contains(u.Id))
                            .Select(u => u.DisplayName);
                        report.ActionItemVerifier = string.Join(";" + Environment.NewLine,
                            lstActionVerifierNames);
                    }
                }
            }
            //Console.WriteLine($"timerMapLocation.Elapsed.TotalSeconds = {timerMapLocation.Elapsed.TotalSeconds}");
        }

        private async Task MapParentLocationNameAsync(List<Guid> opuIds, List<ExportUaucReportFilterModel> listReports)
        {
            var timerMapLocation = new Stopwatch();
            timerMapLocation.Start();

            var listUpdateReports = listReports.Where(d => d.LocationId != null).ToList();
            if (!listUpdateReports.Any()) return;

            var lstLocations = await unitOfWork.MDLocationRepository.GetQuery(t => opuIds.Contains(t.MDEnterpriseId))
                            .Select(t => new LocationMinimumTreeNodeViewModel()
                            {
                                Id = t.Id,
                                Name = t.Name,
                                ParentId = t.LocationParentId
                            })
                            .ToListAsync();
            var rootLocations = lstLocations.Where(t => t.ParentId == null).ToList();
            foreach (var location in rootLocations)
                this.UpdateLocationName(location, lstLocations);

            foreach (var report in listUpdateReports)
            {
                report.ParentLocation = lstLocations.Where(l => report.LocationId == l.Id)
                    .Select(l => l.Name)
                    .FirstOrDefault();
            }

            timerMapLocation.Stop();
            //Console.WriteLine($"timerMapLocation.Elapsed.TotalSeconds = {timerMapLocation.Elapsed.TotalSeconds}");
        }

        private void UpdateLocationName(LocationMinimumTreeNodeViewModel parent, List<LocationMinimumTreeNodeViewModel> lstLocations)
        {
            var lstChildLocations = lstLocations.Where(t => t.ParentId == parent.Id);
            foreach (var location in lstChildLocations)
            {
                location.Name = $"{parent.Name}/{location.Name}";
                UpdateLocationName(location, lstLocations);
            }
        }

        private void MapActivity(List<ExportUaucReportFilterModel> listReports)
        {
            var timerMapActivity = new Stopwatch();
            timerMapActivity.Start();

            var listActivityReports = listReports.Where(u => u.Activity != null).ToList();
            foreach (var report in listActivityReports)
                report.Activity = report.Activity.Substring(1, report.Activity.Length - 2);

            timerMapActivity.Stop();
            //Console.WriteLine($"timerMapActivity.Elapsed.TotalSeconds = {timerMapActivity.Elapsed.TotalSeconds}");
        }
    }
}
