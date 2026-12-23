using System;

namespace Petronas.Core.ViewModel
{
    public abstract class BaseGetViewModel
    {
        public Guid Id { get; set; }
        public string InsertedBy { get; set; }
        public DateTime? InsertedAt { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}