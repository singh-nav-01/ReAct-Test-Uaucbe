using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands
{
    public class GetAllQrCodesCommand : SearchCommand
    {
        public bool IsGetAll { get; set; }

        public Guid? OpuId { get; set; }

        public List<Guid> LocationIds { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public Guid? ActionById { get; set; }

        public bool? IsActive { get; set; }
    }
}
