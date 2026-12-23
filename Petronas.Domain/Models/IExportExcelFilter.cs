using System;

namespace Petronas.Domain.Models
{
    public interface IExportExcelFilter
    {
        DateTime? ObservationDateTime { get; set; }
        string Status { get; set; }
        bool? IsHideForUAUC { get; set; }
        bool IsWFH { get; set; }
        Guid? LocationId { get; set; }
        Guid OpuId { get; set; }
        Guid? BuId { get; set; }
    }
}
