using Petronas.Model.Enums;
using System;

namespace Petronas.Domain.ViewModel.UserTemplate
{
    public class UserTemplateImportViewModel
    {
        #region Properties

        public Guid Id { get; set; }

        public string FileName { get; set; }

        public DateTime InsertedAt { get; set; }

        public string InsertedBy { get; set; }

        public TemplateProgresses Progress { get; set; }

        public string Error { get; set; }

        public int TotalInsertedRecords { get; set; }

        #endregion
    }
}