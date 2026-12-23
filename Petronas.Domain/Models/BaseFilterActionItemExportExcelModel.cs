using Petronas.Model.Entities;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Models
{
    public class BaseFilterActionItemExportExcelModel : IExportExcelFilter
    {
        public string ReferenceNo { get; set; }

        public bool IsUnsafeAct { get; set; }
        public bool IsUnsafeCondition { get; set; }
        public bool IsSafeAct { get; set; }
        public bool IsNearMiss { get; set; }
        public IEnumerable<ActionItem> ActionItems { get; set; }

        public DateTime? ObservationDateTime { get; set; }
        public string Status { get; set; }
        public bool? IsHideForUAUC { get; set; }
        public bool IsWFH { get; set; }
        public bool IsStaff { get; set; }
        public Guid? LocationId { get; set; }
        public Guid OpuId { get; set; }
        public Guid? BuId { get; set; }
        #region Pd&T
        public Guid? LocationPdtId { get; set; }
        public Guid? OpuPdtId { get; set; }
        public Guid? BuPdtId { get; set; }
        #endregion
    }
}
