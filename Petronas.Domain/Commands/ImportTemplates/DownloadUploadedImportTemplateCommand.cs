using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.ImportTemplates
{
    public class DownloadUploadedImportTemplateCommand : ICommand
    {
        #region Properties

        /// <summary>
        /// Id of history about template upload.
        /// This specify the history record contains information when the template had been uploaded.
        /// </summary>
        public Guid ImportTemplateHistoryId { get; set; }

        #endregion
    }
}