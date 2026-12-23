using Petronas.Model.Enums;
using System;

namespace Petronas.Domain.ViewModel.ImportTemplates
{
    public class ImportTemplateHistoryViewModel
    {
        #region Properties

        public Guid Id { get; set; }

        public string FileName { get; set; }

        public DateTime InsertedAt { get; set; }

        public string InsertedBy { get; set; }

        /// <summary>
        /// Whether template is successful, failed or pending, ...
        /// </summary>
        public TemplateProgresses Progress { get; set; }

        /// <summary>
        /// Category of template.
        /// </summary>
        public ImportTemplateCategories Category { get; set; }

        public string Error { get; set; }

        public int TotalInsertedRecords { get; set; }

        #endregion
    }
}