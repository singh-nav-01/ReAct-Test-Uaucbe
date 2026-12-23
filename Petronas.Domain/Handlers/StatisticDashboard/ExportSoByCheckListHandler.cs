using Petronas.Core.Command;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.StatisticDashboard;
using Petronas.Domain.ViewModel.StatisticDashboard;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.StatisticDashboard
{
    public class ExportSoByCheckListHandler : BaseStatisticDashboardHandler, ICommandHandler<ExportToExcelCLCommand, ExportSoByCheckListViewModel>
    {
        public ExportSoByCheckListHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {

        }

        public async Task<ExportSoByCheckListViewModel> ExecuteAsync(ExportToExcelCLCommand request)
        {
            var dtExportColumn = GetColumns();
            var currentDate = DateTime.Now.ToString("yyyyMMdd");
            var listEx = new List<UAUCDashBoardExportViewModel>();
            using (var stream = new MemoryStream())
            {
                if (request.Data.Any())
                {
                    foreach (var item in request.Data)
                    {
                        var data = new UAUCDashBoardExportViewModel();
                        data.CheckListName = item.Name + " " + ":" + " " + item.Y;
                        data.Data = string.Empty;
                        listEx.Add(data);
                        foreach (var itemSub in item.SubData)
                        {
                            var dataSub = new UAUCDashBoardExportViewModel();
                            dataSub.CheckListName = string.Empty;
                            dataSub.Data = itemSub.SubName + " " + ":" + " " + itemSub.SubY;
                            listEx.Add(dataSub);
                        }
                        listEx.Add(new UAUCDashBoardExportViewModel());
                    }
                }

                ExcelHelper.ExportToExcelWithSheetsWithCellReference(listEx, stream, "Checklist", dtExportColumn, GenerateColumns(), false);
                var fileName = string.Format("SafeObservationCheckList_{0}.xlsx", currentDate);

                var exportSoByCheckListResultSO = new ExportSoByCheckListViewModel();
                exportSoByCheckListResultSO.Content = stream.ToArray();
                exportSoByCheckListResultSO.FileName = Path.GetFileName(fileName);

                return exportSoByCheckListResultSO;
            }
        }

        private Dictionary<string, string> GetColumns()
        {
            var column = new Dictionary<string, string>
            {
                {"CheckListName","CheckList Name"},
                { "Data" , "Data"}
            };

            return column;
        }

        private DocumentFormat.OpenXml.Spreadsheet.Columns GenerateColumns()
        {
            var columns = new DocumentFormat.OpenXml.Spreadsheet.Columns();
            var count = 1;

            var columnCheckListName = new DocumentFormat.OpenXml.Spreadsheet.Column() { Min = Convert.ToUInt32(count), Max = Convert.ToUInt32(count), Width = 35D, CustomWidth = true, };
            columns.Append(columnCheckListName);
            count++;

            var columnData = new DocumentFormat.OpenXml.Spreadsheet.Column() { Min = Convert.ToUInt32(count), Max = Convert.ToUInt32(count), Width = 100D, CustomWidth = true, };
            columns.Append(columnData);

            return columns;
        }
    }
}
