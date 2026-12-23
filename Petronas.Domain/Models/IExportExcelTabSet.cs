using System;

namespace Petronas.Domain.Models
{
    public interface IExportExcelTabSet
    {
        Guid? LocationId { get; set; }
        Guid OpuId { get; set; }
        Guid? BuId { get; set; }
    }
}
