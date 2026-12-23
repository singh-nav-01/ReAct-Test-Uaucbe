using System;

namespace Petronas.Domain.ViewModel
{
    public class ZetoTabViewModel
    {
        public Guid? BuId { get; set; }
        public Guid? OpuId { get; set; }
        public string Organization { get; set; }
        public int Count { get; set; }
    }
}
