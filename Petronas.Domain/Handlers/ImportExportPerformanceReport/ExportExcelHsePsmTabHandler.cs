using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using OfficeOpenXml;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using OfficeOpenXml.Style;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.ImportExportPerformanceReport;
using Petronas.Domain.ViewModel;
using Petronas.Domain.ViewModel.Attachment;
using Petronas.Domain.ViewModel.FacilityMonthlyReport;
using Petronas.Domain.ViewModel.PerfomanceReport;
using Petronas.Domain.ViewModel.RCDMonthlyReport;

namespace Petronas.Domain.Handlers.ImportExportPerformanceReport
{
    public class ExportExcelHsePsmTabHandler : BaseHandler, ICommandHandler<ExportExcelHsePsmTabCommand, AttachmentViewModel>
    {
        public ExportExcelHsePsmTabHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public AttachmentViewModel Execute(ExportExcelHsePsmTabCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<AttachmentViewModel> ExecuteAsync(ExportExcelHsePsmTabCommand request)
        {
            string documentName = "FACheckList.xlsx";

            var contentFile = new byte[] { };

            if (request.FacilityMonthlyReportId.HasValue)
            {
                var facilityReportData = await GetFacilityDataToExport(request);
                contentFile = CreateExcelFile(facilityReportData, null);
            }

            if (request.RcdMonthlyReportId.HasValue)
            {
                var rcdReportData = await GetRcdDataToExport(request);
                contentFile = CreateExcelFile(null, rcdReportData);
            }

            var result = new AttachmentViewModel
            {
                ContentFile = contentFile,
                FileType = "application/octet-stream",
                DocumentType = "Other",
                DocumentName = documentName
            };

            return result;
        }

        private async Task<FacilityMonthlyReportViewModel> GetFacilityDataToExport(ExportExcelHsePsmTabCommand request)
        {
            var listSectionNameByTab = GetListSectionNameByTab(request);

            var facilityData = await unitOfWork.FacilityMonthlyReportRepository.GetQuery(x => x.Id == request.FacilityMonthlyReportId)
                        .Select(item => new FacilityMonthlyReportViewModel
                        {
                            Id = item.Id,
                            ReportSectionViewModel = item.FacilityMonthlyReportSection.Where(f => listSectionNameByTab.Contains(f.Name)).OrderBy(f => f.SequenceNo)
                                .Select(section => new FacilityMonthlyReportSectionViewModel
                                {
                                    Id = section.Id,
                                    Name = section.Name,
                                    ReportSubSectionViewModels = section.FacilityMonthlyReportSubSection.OrderBy(f => f.SequenceNo)
                                            .Select(subSection => new FacilityMonthlyReportSubSectionViewModel
                                            {
                                                Id = subSection.Id,
                                                Name = subSection.Name,
                                                ReportDataViewModels =
                                                    subSection.FacilityMonthlyReportData.OrderBy(f => f.SequenceNo)
                                                        .ThenBy(f => f.DisplayName)
                                                        .Select(data => new FacilityMonthlyReportDataViewModel
                                                        {
                                                            Id = data.Id,
                                                            InternalName = data.InternalName,
                                                            DisplayName = data.DisplayName,
                                                            DataType = data.DataType,
                                                            IsRequired = data.IsRequired,
                                                            Value = data.Value,
                                                        })
                                            })
                                })
                        }).FirstOrDefaultAsync();

            return facilityData;
        }

        private async Task<RCDMonthlyReportViewModel> GetRcdDataToExport(ExportExcelHsePsmTabCommand request)
        {
            var listSectionNameByTab = GetListSectionNameByTab(request);

            var rcdData = await unitOfWork.RCDMonthlyReportRepository.GetQuery(x => x.Id == request.RcdMonthlyReportId)
                        .Select(item => new RCDMonthlyReportViewModel
                        {
                            Id = item.Id,
                            ReportSectionViewModels = item.RCDMonthlyReportSection.Where(f => listSectionNameByTab.Contains(f.Name)).OrderBy(f => f.SequenceNo)
                                .Select(section => new RCDMonthlyReportSectionViewModel
                                {
                                    Id = section.Id,
                                    Name = section.Name,
                                    ReportSubSectionViewModels = section.RCDMonthlyReportSubSection.OrderBy(f => f.SequenceNo)
                                            .Select(subSection => new RCDMonthlyReportSubSectionViewModel
                                            {
                                                Id = subSection.Id,
                                                Name = subSection.Name,
                                                ReportDataViewModels = subSection.RCDMonthlyReportData.OrderBy(f => f.SequenceNo).ThenBy(f => f.DisplayName)
                                                       .Select(data => new RCDMonthlyReportDataViewModel
                                                       {
                                                           Id = data.Id,
                                                           InternalName = data.InternalName,
                                                           DisplayName = data.DisplayName,
                                                           DataType = data.DataType,
                                                           IsRequired = data.IsRequired,
                                                           Value = data.Value,
                                                       })
                                            })
                                })
                        }).FirstOrDefaultAsync();

            return rcdData;
        }

        private static List<string> GetListSectionNameByTab(ExportExcelHsePsmTabCommand request)
        {
            var listSectionNameByTab = new List<string>();

            if (request.IsHseTab)
            {
                listSectionNameByTab.Add(
                    Constant.Performance.Migration_SeedData.FacilityMonthlyReportSectionTemplate.General.Name);
                listSectionNameByTab.Add(
                    Constant.Performance.Migration_SeedData.FacilityMonthlyReportSectionTemplate.OccupationSafety.Name);
                listSectionNameByTab.Add(
                    Constant.Performance.Migration_SeedData.FacilityMonthlyReportSectionTemplate.LandTransportSafety.Name);
                listSectionNameByTab.Add(
                    Constant.Performance.Migration_SeedData.FacilityMonthlyReportSectionTemplate.BehaviouralSafety.Name);
                listSectionNameByTab.Add(Constant.Performance.Migration_SeedData.FacilityMonthlyReportSectionTemplate.IHOH.Name);
                listSectionNameByTab.Add(
                    Constant.Performance.Migration_SeedData.FacilityMonthlyReportSectionTemplate.Environment.Name);
                listSectionNameByTab.Add(
                    Constant.Performance.Migration_SeedData.FacilityMonthlyReportSectionTemplate.Others.Name);
            }
            else if (request.IsPmsTab)
            {
                listSectionNameByTab.Add(
                    Constant.Performance.Migration_SeedData.FacilityMonthlyReportSectionTemplate.ProcessSafety.Name);
                listSectionNameByTab.Add(
                    Constant.Performance.Migration_SeedData.FacilityMonthlyReportSectionTemplate.PSMOther.Name);
            }
            return listSectionNameByTab;
        }

        private byte[] CreateExcelFile(FacilityMonthlyReportViewModel facilityData, RCDMonthlyReportViewModel rcdData)
        {
            using (ExcelPackage excelPackage = new ExcelPackage(new MemoryStream()))
            {
                excelPackage.Workbook.Properties.Author = "IAP System";
                excelPackage.Workbook.Properties.Title = "IAP ResourceLoading";
                excelPackage.Workbook.Properties.Comments = "This is IAP auto generated excel";

                GenerateDataToExcel(excelPackage, facilityData, rcdData);

                return excelPackage.GetAsByteArray();
            }
        }

        private void GenerateDataToExcel(ExcelPackage excelPackage, FacilityMonthlyReportViewModel facilityData, RCDMonthlyReportViewModel rcdData)
        {
            excelPackage.Workbook.Worksheets.Add("Monthly Performance");
            var worksheet = excelPackage.Workbook.Worksheets[1];

            //Set width column
            worksheet.Column(1).Width = 70;
            worksheet.Column(2).Width = 20;
            worksheet.Column(3).Width = 20;
            worksheet.Column(4).Width = 20;

            //--------------------------HEADER------------------------------------------------
            using (ExcelRange range = worksheet.Cells["A1"])
            {
                range.Merge = true;
                range.Value = "Performance Indicator";
                SetHeaderStyle(range);
            }

            using (ExcelRange range = worksheet.Cells["B1"])
            {
                range.Merge = true;
                range.Value = "Value";
                SetHeaderStyle(range);
            }

            using (ExcelRange range = worksheet.Cells["C1"])
            {
                range.Merge = true;
                range.Value = "Remark";
                SetHeaderStyle(range);
            }

            using (ExcelRange range = worksheet.Cells["D1"])
            {
                range.Merge = true;
                range.Value = "Format";
                SetHeaderStyle(range);
            }
            //-------------------------------------------------Body-----------------------------------------------
            int columnNo = 2; //Start body from 2 

            if (facilityData != null)
                GenerateExcelBodyFacilityReport(facilityData, worksheet, columnNo);

            if (rcdData != null)
                GenerateExcelBodyRcdReport(rcdData, worksheet, columnNo);
        }

        private static void GenerateExcelBodyFacilityReport(FacilityMonthlyReportViewModel data, ExcelWorksheet worksheet, int columnNo)
        {
            var hiddenData = new ExcelDataPerfomanceReportViewModel { Items = new List<ReportDataExcelItem>() };

            foreach (var section in data.ReportSectionViewModel)
            {
                foreach (var subSection in section.ReportSubSectionViewModels)
                {
                    foreach (var reportData in subSection.ReportDataViewModels)
                    {
                        var itemData = new ReportDataExcelItem { InternalName = reportData.InternalName };

                        using (ExcelRange range = worksheet.Cells["A" + columnNo])
                        {
                            range.Merge = true;
                            range.Value = reportData.DisplayName;
                            SetBorderStyle(range);
                        }

                        using (ExcelRange range = worksheet.Cells["B" + columnNo])
                        {
                            range.Merge = true;
                            range.Value = reportData.Value;
                            itemData.ExcelAddressValue = range.Address;
                            SetBorderStyle(range);
                        }

                        using (ExcelRange range = worksheet.Cells["C" + columnNo])
                        {
                            range.Merge = true;
                            range.Value = reportData.Remark;
                            itemData.ExcelAddressRemark = range.Address;
                            SetBorderStyle(range);
                        }

                        using (ExcelRange range = worksheet.Cells["D" + columnNo])
                        {
                            range.Merge = true;
                            range.Value = reportData.DataType;
                            SetBorderStyle(range);
                        }
                        hiddenData.Items.Add(itemData);
                        columnNo++;
                    }
                }
            }

            //Hiddendata
            using (ExcelRange range = worksheet.Cells[Constant.ExcelImportExportDataEddress.L1])
            {
                range.Merge = true;
                range.Value = JsonConvert.SerializeObject(hiddenData); // Convert object to json
                range.Style.Font.Color.SetColor(Color.White);
            }
        }

        private static void GenerateExcelBodyRcdReport(RCDMonthlyReportViewModel data, ExcelWorksheet worksheet, int columnNo)
        {
            var hiddenData = new ExcelDataPerfomanceReportViewModel { Items = new List<ReportDataExcelItem>() };
            foreach (var section in data.ReportSectionViewModels)
            {
                foreach (var subSection in section.ReportSubSectionViewModels)
                {
                    foreach (var reportData in subSection.ReportDataViewModels)
                    {
                        var itemData = new ReportDataExcelItem { InternalName = reportData.InternalName };
                        using (ExcelRange range = worksheet.Cells["A" + columnNo])
                        {
                            range.Merge = true;
                            range.Value = reportData.DisplayName;
                            SetBorderStyle(range);
                        }

                        using (ExcelRange range = worksheet.Cells["B" + columnNo])
                        {
                            range.Merge = true;
                            range.Value = reportData.Value;
                            SetBorderStyle(range);
                            itemData.ExcelAddressValue = range.Address;
                        }

                        using (ExcelRange range = worksheet.Cells["C" + columnNo])
                        {
                            range.Merge = true;
                            range.Value = reportData.Remark;
                            SetBorderStyle(range);
                            itemData.ExcelAddressRemark = range.Address;
                        }

                        using (ExcelRange range = worksheet.Cells["D" + columnNo])
                        {
                            range.Merge = true;
                            range.Value = reportData.DataType;
                            SetBorderStyle(range);
                        }
                         hiddenData.Items.Add(itemData);
                        columnNo++;
                    }
                }
            }

            //Hiddendata
            using (ExcelRange range = worksheet.Cells[Constant.ExcelImportExportDataEddress.L1])
            {
                range.Merge = true;
                range.Value = JsonConvert.SerializeObject(hiddenData); // Convert object to json
                range.Style.Font.Color.SetColor(Color.White);
            }
        }

        private static void SetHeaderStyle(ExcelRange range)
        {
            range.Style.Font.Bold = true;
            range.Style.Font.Color.SetColor(Color.White);
            range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
            range.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 161, 156));
            range.Style.Border.BorderAround(ExcelBorderStyle.Thin, Color.Black);
        }

        private static void SetBorderStyle(ExcelRange range)
        {
            range.Style.Border.BorderAround(ExcelBorderStyle.Thin, Color.Black);
        }
    }
}
