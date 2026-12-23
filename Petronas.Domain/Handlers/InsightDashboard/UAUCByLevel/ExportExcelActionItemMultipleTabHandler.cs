using ClosedXML.Excel;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Core.Helpers.CustomAttributes;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class ExportExcelActionItemMultipleTabHandler : BaseExportExcelHandler, ICommandHandler<ExportExcelActionItemMultipleTabCommand, FileDownloadViewModel>
    {
        public ExportExcelActionItemMultipleTabHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<FileDownloadViewModel> ExecuteAsync(ExportExcelActionItemMultipleTabCommand request)
        {
            var xlWorkbook = new XLWorkbook();

            string levelName = GetLevelName(request);
            string fileName = $"{levelName}_UAUCByLevel_ActionItem_{DateTime.Now.ToString("yyyyMMdd")}.xlsx";
            var fileDownload = new FileDownloadViewModel()
            {
                FileName = fileName,
                FileStream = new MemoryStream()
            };
            await this.UpdateHierachyToRequestMultipleTabAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery(t => !t.IsSafeAct)
                .Select(d => new BaseFilterActionItemExportExcelModel()
                {
                    ReferenceNo = d.ReportNo,

                    IsUnsafeAct = d.IsUnsafeAct,
                    IsUnsafeCondition = d.IsUnsafeCondition,
                    IsSafeAct = d.IsSafeAct,
                    ActionItems = d.ActionItems,

                    ObservationDateTime = d.ObservationDateTime,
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

            //#region filter by Tab Name
            //switch (request.TabName)
            //{
            //    case Constant.UAUCInsight.TabName.CORPORATION:
            //    case Constant.UAUCInsight.TabName.BU:
            //        break;
            //    case Constant.UAUCInsight.TabName.OPU:
            //        if (request.SubBuId != null)
            //            query = query.Where(d => request.ChildLocationLeafIds.Contains(d.OpuId.Value));
            //        else
            //            query = query.Where(d => d.LocationId == request.ChildLocationId || request.ChildLocationLeafIds.Contains(d.LocationId.Value));
            //        break;
            //}
            //#endregion

            #region filter by Child Tab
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
            #endregion

            query = query.Where(d => d.IsNearMiss == false);
            query = this.ApplySearchFilter(query, request);

            query = query.OrderBy(o => o.ReferenceNo);

            // Foreach to search for multy enterprise
            var lstClosedStatus = new List<string>
            {
                Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.Draft,
                Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionCancelled,
                Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionVerified,
            };

            var finalQuery = query.SelectMany(d => d.ActionItems)
                .Where(t => t.Status != null && t.Status != "" && !lstClosedStatus.Contains(t.Status))
                .Select(d => new ExportExcelActionItemMultipleModel()
                {
                    Id = d.Id,
                    ReportRefNo = d.UAUCReport.ReportNo,
                    RunningNumber = d.RunningNumber,
                    Description = d.ActionDescription,
                    Status = d.Status,
                    DueDate = d.DueDate,
                    ActionPartyEmail = d.ActionPartyUser.Email,
                    ActionVerifierEmail = d.ActionVerifierUser.Email,
                    CompletedDate = d.CompletionDate,
                    UpdatedAt = d.UpdatedAt,
                    ReportStatus = d.UAUCReport.Status,
                    LocationId = d.UAUCReport.LocationId,
                    OpuId = d.UAUCReport.MDEnterpriseId,
                    BuId = d.UAUCReport.BuId,
                });
            var listReports = finalQuery.ToList();

            var fromOverdueDate = DateTime.Today;
            var toOverdueDate = DateTime.Today.AddDays(request.OverdueDateRange).AddDays(1).AddSeconds(-1);

            foreach (var item in request.Tabset)
            {
                var listItems = FilterByTabName(request, listReports, item);
                if (!listItems.Any()) continue;
                listItems.ForEach(a =>
                {
                    if (a.ReportStatus == Constant.UAUC.UAUCReportStatus.Closed)
                        a.ActionItemCategory = Constant.UAUCInsight.ChildTabNameActionItem.ClosedWithActionItem;
                    else if (a.DueDate < fromOverdueDate && !lstClosedStatus.Contains(a.Status))
                        a.ActionItemCategory = Constant.UAUCInsight.ChildTabNameActionItem.Overdue;
                    else if (fromOverdueDate <= a.DueDate && a.DueDate <= toOverdueDate && !lstClosedStatus.Contains(a.Status))
                        a.ActionItemCategory = Constant.UAUCInsight.ChildTabNameActionItem.OverdueLowerOrEqualDay;
                    else if (a.DueDate > toOverdueDate && !lstClosedStatus.Contains(a.Status))
                        a.ActionItemCategory = Constant.UAUCInsight.ChildTabNameActionItem.OverdueGreatDay;
                });

                var filterTableResult = CommonHelper.ConvertListToDataTable(listItems, typeof(ExcelHeaderAttribute));
                try
                {
                    xlWorkbook.Worksheets.Add(filterTableResult, item.Organization);
                }
                catch (ArgumentException e)
                {
                    xlWorkbook.Worksheets.Add(filterTableResult, item.Organization.Substring(0, 31));
                }
            }
            if (!xlWorkbook.Worksheets.Any())
            {
                var emptyResult = CommonHelper.ConvertListToDataTable(new List<ExportExcelActionItemMultipleModel>(), typeof(ExcelHeaderAttribute));
                xlWorkbook.Worksheets.Add(emptyResult, "Empty");
            }
            // End loop

            xlWorkbook.SaveAs(fileDownload.FileStream);
            fileDownload.FileStream.Position = 0;

            var result = new FileDownloadViewModel
            {
                FileName = fileDownload.FileName,
                FileStream = fileDownload.FileStream
            };
            return result;
        }
    }
}
