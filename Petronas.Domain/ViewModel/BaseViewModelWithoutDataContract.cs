using System;

namespace Petronas.Domain.ViewModel
{
    public abstract class BaseViewModelWithoutDataContract
    {
        public Guid Id { get; set; }
        public string InsertedBy { get; set; }
        public DateTime? InsertedAt { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}