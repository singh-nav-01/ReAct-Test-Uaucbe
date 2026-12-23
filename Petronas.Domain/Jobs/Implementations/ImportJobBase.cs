using ClosedXML.Excel;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Model.Enums;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Jobs.Implementations
{
    public class ImportJobBase
    {
        #region Methods

        /// <summary>
        ///     Update user import history.
        /// </summary>
        /// <returns></returns>
        protected virtual async Task UpdateImportHistoryAsync(Guid importTemplateUploadHistoryId,
            XLWorkbook xlWorkbook, TemplateProgresses? progress, string error = null, int? rows = null)
        {
            using (var dbContext = new PetronasDbContext())
            using (IPetronasUnitOfWork unitOfWork = new PetronasUnitOfWork(null, dbContext, null))
            {
                // Find the user import history by using id.
                var importTemplateUploadHistory =
                    unitOfWork.ImportTemplateUploadHistoriesRepository.GetQuery(
                            x => x.Id == importTemplateUploadHistoryId)
                        .FirstOrDefault();

                // No history has been found.
                if (importTemplateUploadHistory == null)
                    return;

                try
                {
                    // Save the workbook as a stream.
                    if (xlWorkbook != null)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            xlWorkbook.SaveAs(memoryStream);

                            // Seek the stream to the beginning.
                            memoryStream.Seek(0, SeekOrigin.Begin);

                            // Save the updated spreadsheet back to the database.
                            importTemplateUploadHistory.Content = memoryStream.ToArray();
                        }
                    }
                }
                catch (Exception exception)
                {
                    // Suppress the error.
                    // TODO: Implement logging here.
                }

                if (progress != null)
                    importTemplateUploadHistory.Progress = progress.Value;

                if (progress == TemplateProgresses.Failed && !string.IsNullOrWhiteSpace(error))
                    importTemplateUploadHistory.Error = error;

                if (rows != null)
                    importTemplateUploadHistory.TotalRecords = rows.Value;

                unitOfWork.ImportTemplateUploadHistoriesRepository.Update(importTemplateUploadHistory);
                await unitOfWork.SaveChangesAsync();
            }
        }

        #endregion
    }
}