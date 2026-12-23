namespace Petronas.Domain.ViewModel.ImportTemplates
{
    public class DownloadImportTemplateResultViewModel
    {
        #region Properties

        /// <summary>
        /// Name of template file.
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// Content of template file.
        /// </summary>
        public byte[] Content { get; set; }

        #endregion
    }
}