using Petronas.Model.Enums;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.ImportTemplates
{
    public class SearchImportTemplateUploadHistoriesCommand : SearchCommand
    {
        #region Properties

        public DateTime? ImportedFrom { get; set; }

        public DateTime? ImportedTo { get; set; }

        /// <summary>
        /// Categories of template that needs searching.
        /// </summary>
        public HashSet<ImportTemplateCategories> Categories { get; set; }

        #endregion
    }
}