using System;

namespace Petronas.Domain.ViewModel
{
    public class UaucAnalyticZetoItemViewModel
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
        public byte[] ImgUrl { get; set; }
        public bool IsActiveMisc { get; set; }
        public byte[] MiscImgUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
