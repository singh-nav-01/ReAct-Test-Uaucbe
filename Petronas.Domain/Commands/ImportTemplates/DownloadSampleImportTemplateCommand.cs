using Petronas.Core.Command;
using Petronas.Domain.ViewModel.ImportTemplates;
using Petronas.Model.Enums;

namespace Petronas.Domain.Commands.ImportTemplates
{
    /// <summary>
    /// Command for download sample import template file.
    /// </summary>
    public class DownloadSampleImportTemplateCommand : ICommand<DownloadImportTemplateResultViewModel>
    {
        #region Properties

        /// <summary>
        /// Category of import template.
        /// </summary>
        public ImportTemplateCategories Category { get; set; }

        #endregion
    }
}