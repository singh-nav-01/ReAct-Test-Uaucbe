using ClosedXML.Excel;
using System;

namespace Petronas.Domain.Models
{
    public class ChecklistRowModel
    {
        #region Properties
        public Guid? ChildId { get; set; }
        public Guid? ParentId { get; set; }
        /// <summary>
        /// Name of parent checklist.
        /// </summary>
        public string ChecklistParentName { get; set; }

        /// <summary>
        /// Name of checklist.
        /// </summary>
        public string ChecklistName { get; set; }

        /// <summary>
        /// Type of checklist.
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Row in excel file.
        /// </summary>
        public IXLRow Row { get; set; }

        public bool IsChildless => string.IsNullOrWhiteSpace(ChecklistName);

        public bool IsHasError { get; set; }
        #endregion
    }
}