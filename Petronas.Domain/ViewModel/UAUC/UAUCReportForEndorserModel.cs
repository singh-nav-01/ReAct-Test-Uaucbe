using System;

namespace Petronas.Domain.ViewModel.UAUC
{
    public class UaucReportForEndorserModel
    {
        public Guid Id { get; set; }
        public bool? IsProcessSafety { get; set; }
        public bool IsClosed { get; set; }
        public string Remark { get; set; }
    }
}
