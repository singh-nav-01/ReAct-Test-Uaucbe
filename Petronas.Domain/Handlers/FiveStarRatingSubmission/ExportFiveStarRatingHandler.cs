using ClosedXML.Excel;
using Petronas.Core.Command;
using Petronas.Core.Helpers;
using Petronas.Core.Helpers.CustomAttributes;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FiveStarRatingSubmission
{
    public class ExportFiveStarRatingHandler : BaseHandler, ICommandHandler<ExportFiveStarRatingCommand, FileDownloadViewModel>
    {
        public ExportFiveStarRatingHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public async Task<FileDownloadViewModel> ExecuteAsync(ExportFiveStarRatingCommand request)
        {
            var xlWorkbook = new XLWorkbook();
            var fileDownload = new FileDownloadViewModel()
            {
                FileName = $"{DateTime.Now.ToShortDateString()}-Rating-Submission",
                FileStream = new MemoryStream()
            };
            var dataTable = CommonHelper.ConvertListToDataTable(request.Items, typeof(ExcelHeaderAttribute));
            xlWorkbook.Worksheets.Add(dataTable, "Rating Submission");

            xlWorkbook.SaveAs(fileDownload.FileStream);
            fileDownload.FileStream.Position = 0;
            return fileDownload;
        }
    }
}
