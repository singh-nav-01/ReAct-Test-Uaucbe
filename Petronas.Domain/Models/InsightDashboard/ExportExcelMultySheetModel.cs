using System;
using System.Collections.Generic;

namespace Petronas.Domain.Models
{
    public class ExportExcelMultySheetModel
    {
        public ExportExcelMultySheetModel()
        {
            ChildLocationLeafIds = new List<Guid>();
        }

        public Guid? BuId { get; set; }
        public Guid? OpuId { get; set; }
        public Guid? LocationId { get; set; }
        public string Organization { get; set; }

        public Guid? ChildLocationId { get; set; }
        public List<Guid> ChildLocationLeafIds { get; set; } // From Request filter
    }
}
