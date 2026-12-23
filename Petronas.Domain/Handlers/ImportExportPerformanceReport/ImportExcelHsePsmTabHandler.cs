using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using OfficeOpenXml;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.ImportExportPerformanceReport;
using Petronas.Domain.ViewModel.PerfomanceReport;
using static System.Decimal;

namespace Petronas.Domain.Handlers.ImportExportPerformanceReport
{
    public class ImportExcelHsePsmTabHandler : BaseHandler, ICommandHandler<ImportExcelHsePsmTabCommand, bool>
    {
        public ImportExcelHsePsmTabHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public bool Execute(ImportExcelHsePsmTabCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(ImportExcelHsePsmTabCommand request)
        {
            var data = new ExcelDataPerfomanceReportViewModel();
            using (MemoryStream ms = new MemoryStream(request.FileData))
            using (ExcelPackage package = new ExcelPackage(ms))
            {
                if (package.Workbook.Worksheets.Count > 0)
                {
                    foreach (ExcelWorksheet worksheet in package.Workbook.Worksheets)
                    {
                        //Managerment System MS 
                        var msCellData = worksheet.Cells[Constant.ExcelImportExportDataEddress.L1];
                        if (msCellData.Value != null)
                            data = GetDataFromExcel(msCellData, worksheet);

                        //validation
                        if (msCellData.Value == null)
                            throw new ArgumentException(Constant.ErrorFromServer + "The excel file is in wrong format. Please check it again.");
                    }
                }
            }

            var dataInternalNames = data.Items.Select(x => x.InternalName);

            if (request.FacilityMonthlyReportId.HasValue)
            {
                var facilityDatas = await unitOfWork.FacilityMonthlyReportDataRepository.GetQuery()
                                                    .Where(x => x.FacilityMonthlyReportId == request.FacilityMonthlyReportId.Value && dataInternalNames.Contains(x.InternalName))
                                                    .ToListAsync();

                if (facilityDatas.Count == 0)
                    throw new ArgumentException(Constant.ErrorFromServer + "The excel file is in wrong format. Please check it again.");

                foreach (var facilityData in facilityDatas)
                {
                    var item = data.Items.FirstOrDefault(x => x.InternalName == facilityData.InternalName);
                    if (item == null)
                        continue;

                    //Update data from excel
                    if (facilityData.HasSystemValue.HasValue && facilityData.HasSystemValue.Value)
                    {
                        facilityData.SystemValue = item.Value;
                    }
                    else
                    {
                        facilityData.Value = item.Value;
                    }
                    facilityData.PIRemark = item.Remark;
                }
            }

            if (request.RcdMonthlyReportId.HasValue)
            {
                bool? isOnshore = await unitOfWork.RCDMonthlyReportRepository.GetQuery()
                    .Where(t => t.Id == request.RcdMonthlyReportId.Value)
                    .Select(t => t.Location.IsOnShore)
                    .FirstOrDefaultAsync();

                var rcdDatas = await unitOfWork.RCDMonthlyReportDataRepository.GetQuery()
                                               .Where(x => x.RCDMonthlyReportId == request.RcdMonthlyReportId.Value && dataInternalNames.Contains(x.InternalName))
                                               .ToListAsync();

                if (rcdDatas.Count == 0)
                    throw new ArgumentException(Constant.ErrorFromServer + "The excel file is in wrong format. Please check it again.");

                foreach (var rcdData in rcdDatas)
                {
                    var item = data.Items.FirstOrDefault(x => x.InternalName == rcdData.InternalName);
                    if (item == null)
                        continue;

                    if (isOnshore ?? false)
                    {
                        if (rcdData.HasSystemValue.HasValue && rcdData.HasSystemValue.Value)
                        {
                            rcdData.OnshoreSystemValue = item.Value;
                            rcdData.SystemValue = item.Value;
                        }
                        else
                        {
                            rcdData.OnshoreValue = item.Value;
                        }
                    }
                    else
                    {
                        if (rcdData.HasSystemValue.HasValue && rcdData.HasSystemValue.Value)
                        {
                            rcdData.OffshoreSystemValue = item.Value;
                            rcdData.SystemValue = item.Value;
                        }
                        else
                        {
                            rcdData.OffshoreValue = item.Value;
                        }
                    }
                    //Update data from excel
                    rcdData.Value = item.Value;
                    rcdData.PIRemark = item.Remark;
                }
            }

            return await unitOfWork.SaveChangesAsync() > 0;
        }

        private static ExcelDataPerfomanceReportViewModel GetDataFromExcel(ExcelRange cellData, ExcelWorksheet worksheet)
        {
            ExcelDataPerfomanceReportViewModel data;
            try
            {
                // Convert json to object 
                data = JsonConvert.DeserializeObject<ExcelDataPerfomanceReportViewModel>(cellData.Value.ToString());

                foreach (var item in data.Items)
                {
                    decimal value;
                    if (TryParse(worksheet.Cells[item.ExcelAddressValue].Value?.ToString(), out value))
                        item.Value = value;

                    item.Remark = worksheet.Cells[item.ExcelAddressRemark].Value?.ToString();
                }
            }
            catch (Exception)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "The excel file is in wrong format. Please check it again.");
            }

            return data;
        }
    }
}