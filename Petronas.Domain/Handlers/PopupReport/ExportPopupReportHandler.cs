using ClosedXML.Excel;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Extensions;
using Petronas.Core.Helpers;
using Petronas.Core.Helpers.CustomAttributes;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Handlers.StatisticDashboard;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel.Common;
using Petronas.Domain.ViewModel.UAUC;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class ExportPopupReportHandler : BaseStatisticDashboardHandler, ICommandHandler<UAUCReportSearchPopupCommand, ExportUaucReportStreamViewModel>
    {
        public ExportPopupReportHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<ExportUaucReportStreamViewModel> ExecuteAsync(UAUCReportSearchPopupCommand request)
        {
            #region 1. Query filter Report
            var timer1 = new Stopwatch();
            timer1.Start();
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCStatisticDto()
                {
                    ObservationDateTime = d.ObservationDateTime,
                    IsWFH = d.IsWFH,
                    ReportId = d.Id,
                    Status = d.Status,
                    Department = d.Department,
                    ReporterId = d.ReporterId,
                    Reporter = d.Reporter,

                    BuId = d.BuId,
                    OpuId = d.MDEnterpriseId,
                    LocationId = d.LocationId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,       
                    IsFromMobile = d.IsFromMobile,
                    IsGeneratedByPublicForm = d.IsGeneratedByPublicForm
                });

            if (request.IssueCategory == Constant.UAUCStatisticDashboard.PopupReportCategory.HighestDepartmentReporter
                || request.IssueCategory == Constant.UAUCStatisticDashboard.PopupReportCategory.HighestReporter)
            {
                query = query.Where(q => q.Status != null && q.Status != "");
            }

            query = this.ApplyFilter(query, request);

            var referenceUsers = unitOfWork.UserRepository.GetQuery();
            var uAucReportIds = new List<Guid>();

            switch (request.IssueCategory)
            {
                case Constant.UAUCStatisticDashboard.PopupReportCategory.CheckList:
                    if (request.IssueType == Constant.UAUC.EnumerationItemName.HazardClassification.SafeObservation)
                    {
                        request.IssueType = Constant.UAUC.EnumerationItemName.HazardClassification.SafeAct;
                    }

                    var uAucReportClQuery = unitOfWork.UAUCReportChecklistRepository.GetQuery();
                    var checkListTypeQuery = unitOfWork.MDCheckListRepository.GetQuery(true).Where(c => c.Type == request.IssueType);

                    var reportChecklistTypeQuery = from ucl in uAucReportClQuery
                                                   join q in query on ucl.UAUCReportId equals q.ReportId
                                                   join c in checkListTypeQuery on ucl.ChecklistId equals c.Id
                                                   select new
                                                   {
                                                       ChecklistId = ucl.ChecklistId,
                                                       ReportId = ucl.UAUCReportId,
                                                       ParentChecklistId = ucl.ParentChecklistId ?? ucl.ChecklistId,
                                                       ParentName = ucl.ParentChecklist.Name.Trim() ?? c.Name,
                                                       CheckListName = c.Name
                                                   };

                    var reportChecklistType = await reportChecklistTypeQuery.ToListAsync();
                    var checklistParentName = request.IssueName;

                    var lstValidChildChecklistName = reportChecklistType
                        .Where(c => c.ParentName == checklistParentName && c.ParentChecklistId != c.ChecklistId)
                        .Select(c => new { c.CheckListName })
                        .GroupBy(c => c.CheckListName)
                        .Select(c => c.Key);

                    uAucReportIds = reportChecklistType.Where(x => (x.ParentName == checklistParentName)
                                                                   || (x.ParentName == checklistParentName
                                                                   && lstValidChildChecklistName.Contains(x.CheckListName)))
                        .Select(x => x.ReportId)
                        .Distinct()
                        .ToList();
                    break;
                case Constant.UAUCStatisticDashboard.PopupReportCategory.HighestDepartmentReporter:
                    uAucReportIds = await query.Where(q => q.Department == request.IssueName).Select(q => q.ReportId).ToListAsync();
                    break;
                case Constant.UAUCStatisticDashboard.PopupReportCategory.HighestReporter:
                    if (request.IssueType == "Staff")
                    {
                        if (request.IssueId != null)
                        {
                            var reporterStaff = await referenceUsers.FirstOrDefaultAsync(r => r.DisplayName == request.IssueName && r.Id == request.IssueId);
                            if (reporterStaff != null)
                            {
                                var reporterStaffId = reporterStaff.Id;
                                uAucReportIds = await query.Where(q => q.ReporterId == reporterStaffId).Select(q => q.ReportId).ToListAsync();
                            }
                        }
                    }
                    else
                    {
                        var reporterContractorName = request.IssueName;
                        if (request.IssueId != null)
                        {
                            var reporterContractorHasId = await referenceUsers.FirstOrDefaultAsync(r => r.DisplayName == request.IssueName && r.Id == request.IssueId);
                            if (reporterContractorHasId != null)
                            {
                                var reporterContractorId = reporterContractorHasId.Id;
                                uAucReportIds = await query.Where(q => q.ReporterId == reporterContractorId).Select(q => q.ReportId).ToListAsync();
                            }
                        }
                        else
                            uAucReportIds = await query.Where(q => q.Reporter == reporterContractorName).Select(q => q.ReportId).ToListAsync();
                    }
                    break;
                case Constant.UAUCStatisticDashboard.PopupReportCategory.HighestDepartmentReporterWFH:
                    uAucReportIds = await query.Where(q => q.Department == request.IssueName && q.IsWFH).Select(q => q.ReportId).ToListAsync();
                    break;
                case Constant.UAUCStatisticDashboard.PopupReportCategory.HighestReporterWFH:
                    if (request.IssueType == "Staff")
                    {
                        if (request.IssueId != null)
                        {
                            var reporterStaff = await referenceUsers.FirstOrDefaultAsync(r => r.DisplayName == request.IssueName && r.Id == request.IssueId);
                            if (reporterStaff != null)
                            {
                                var reporterStaffId = reporterStaff.Id;
                                uAucReportIds = await query.Where(q => q.ReporterId == reporterStaffId && q.IsWFH).Select(q => q.ReportId).ToListAsync();
                            }
                        }
                    }
                    else
                    {
                        var reporterContractorName = request.IssueName;
                        if (request.IssueId != null)
                        {
                            var reporterContractorHasId = await referenceUsers.FirstOrDefaultAsync(r => r.DisplayName == request.IssueName && r.Id == request.IssueId);
                            if (reporterContractorHasId != null)
                            {
                                var reporterContractorId = reporterContractorHasId.Id;
                                uAucReportIds = await query.Where(q => q.ReporterId == reporterContractorId && q.IsWFH).Select(q => q.ReportId).ToListAsync();
                            }
                        }
                        else
                            uAucReportIds = await query.Where(q => q.Reporter == reporterContractorName && q.IsWFH).Select(q => q.ReportId).ToListAsync();
                    }
                    break;
            }

            var joinedQuery = unitOfWork.UAUCReportRepository.GetQuery(c => uAucReportIds.Contains(c.Id)).Select(q => new ExportUaucReportFilterModel()
            {
                Id = q.Id,
                ReportNo = q.ReportNo,
                Observation = q.Observation,
                HazardClassification = q.HazardClassification,
                Reporter = q.ReporterId != null ? q.ReporterUser.DisplayName : q.Reporter,
                EmailReporter = q.ReporterId != null 
                                    ? q.ReporterUser.Email 
                                    : string.Empty,
                ObserverEmail = q.ObserverEmail,
                IsSafeAct = q.IsSafeAct,
                IsUnsafeCondition = q.IsUnsafeCondition,
                IsUnsafeAct = q.IsUnsafeAct,
                IsWFH = q.IsWFH,
                IsStaff = q.IsStaff,
                ExactLocation = q.ExactLocation,
                Department = q.Department,
                OracleCompanyName = q.OracleCompanyName,
                SponsoringDepartment = q.SponsoringDepartment.Name,
                ActivityPerformedBy = q.ActivityPerformedBy,
                Activity = q.ActivityNames,
                ObservationDateTime = q.ObservationDateTime,
                SubmittedDate = q.SubmittedDate,
                Status = q.Status,
                IsProcessSafety = q.IsProcessSafety,
                LocationId = q.LocationId,
                LocationName = q.Location.Name,
                HazardDescription = q.HazardDescription,
                CorrectionImmediateAction = q.CorrectionImmediateAction,
                EndorserUserName = q.EndorserUser.DisplayName,
                EndorserUserId = q.EndorserUserId,
                StopWork = q.StopWork,
                ActionTaken = q.IsUnsafeAct || q.IsUnsafeCondition ? null : q.ActionTaken,
                TypeOfSubmission = q.TypeOfSubmission,
                Checklist = q.Checklist,
                OtherObservers = q.UAUCReportOtherObservers.OrderBy(oo => oo.InsertedAt)
                    .Select(oo => new OtherObserverInfoModel()
                    {
                        DisplayName = oo.DisplayName,
                        IsRegisterUser = oo.IsRegisterUser,
                        Email = oo.User.Email
                    }),

                InsertedAt = q.InsertedAt,
                IsFromMobile = q.IsFromMobile,
                IsGeneratedByPublicForm = q.IsGeneratedByPublicForm
            });

            //Order
            if (string.IsNullOrEmpty(request.OrderBy))
                joinedQuery = joinedQuery.OrderByDescending(o => o.InsertedAt);
            else
                joinedQuery = joinedQuery.OrderByExtensition(request.OrderBy, request.OrderDirection);

            var listReports = await joinedQuery.Take(request.LimitReport).ToListAsync();
            listReports.ForEach(t =>
            {
                t.EmailReporter = string.IsNullOrEmpty(t.EmailReporter) && !string.IsNullOrEmpty(t.ObserverEmail) 
                                    ? t.ObserverEmail 
                                    : t.EmailReporter;
                t.SubmittedDate = t.SubmittedDate.ConvertToLocalTime();
            });
            timer1.Stop();
            #endregion

            #region 2. Update additions info
            var timer2 = new Stopwatch();
            timer2.Start();
            await this.MapParentLocationName(request.OrganizationId.Value, listReports);
            this.MapActivity(listReports);
            this.MapChecklist(listReports);
            timer2.Stop();
            #endregion

            #region 3. Export to Excel file stream - by CloseXml
            var timer3 = new Stopwatch();
            timer3.Start();

            var listExcelModel = listReports.Select(d => new ExportUaucReportModel()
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
                ReportingChannel = UaucFunctionHelper.GetReportChannel(d.IsGeneratedByPublicForm, d.IsFromMobile)
            })
            .ToList();

            var reportByRefNoDt = CommonHelper.ConvertListToDataTableWithPosition(listExcelModel, typeof(ExcelHeaderAttribute));
            reportByRefNoDt.TableName = "Report by Reference No.";

            var reportByChecklistDt = new DataTable("Segregated by Checklist");
            DataColumn checklistCol = null;
            foreach (DataColumn col in reportByRefNoDt.Columns)
            {
                if (col.ColumnName == "Classification Checklist")
                    checklistCol = reportByChecklistDt.Columns.Add(col.ColumnName, col.DataType);
                else
                    reportByChecklistDt.Columns.Add(col.ColumnName, col.DataType);
            }
            for (int i = 0; i < listExcelModel.Count; i++)
            {
                var excelModel = listExcelModel[i];
                if (excelModel.Checklists == null || excelModel.Checklists.Count == 0 || excelModel.Checklists.Count == 1)
                {
                    var values = reportByRefNoDt.Rows[i].ItemArray;
                    var newRow = reportByChecklistDt.Rows.Add(values);
                }
                else
                {
                    foreach (var checklist in excelModel.Checklists)
                    {
                        var values = reportByRefNoDt.Rows[i].ItemArray;
                        var newRow = reportByChecklistDt.Rows.Add(values);
                        newRow[checklistCol] = checklist;
                    }
                }
            }

            var result = new ExportUaucReportStreamViewModel();
            result.FileName = $"UAUC_Report_{DateTime.Today.ToString("dd MMM yyyy")}.xlsx";
            result.FileStream = new MemoryStream();
            using (var excelWorkbook = new XLWorkbook())
            {
                excelWorkbook.Worksheets.Add(reportByRefNoDt, reportByRefNoDt.TableName);
                excelWorkbook.Worksheets.Add(reportByChecklistDt, reportByChecklistDt.TableName);

                excelWorkbook.SaveAs(result.FileStream);
                result.FileStream.Position = 0;
            }
            timer3.Stop();
            #endregion

            Console.WriteLine($"timer1.Elapsed.TotalSeconds = {timer1.Elapsed.TotalSeconds}");
            Console.WriteLine($"timer2.Elapsed.TotalSeconds = {timer2.Elapsed.TotalSeconds}");
            Console.WriteLine($"timer3.Elapsed.TotalSeconds = {timer3.Elapsed.TotalSeconds}");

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
            }
            //timerMapChecklist.Stop();
            //Console.WriteLine($"timerMapChecklist.Elapsed.TotalSeconds = {timerMapChecklist.Elapsed.TotalSeconds}");
        }

        private async Task MapParentLocationName(Guid organizationId, List<ExportUaucReportFilterModel> listReports)
        {
            var timerMapLocation = new Stopwatch();
            timerMapLocation.Start();

            var listUpdateReports = listReports.Where(d => d.LocationId != null).ToList();
            if (!listUpdateReports.Any()) return;

            var lstLocations = await unitOfWork.MDLocationRepository.GetQuery(t => t.MDEnterpriseId == organizationId)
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
