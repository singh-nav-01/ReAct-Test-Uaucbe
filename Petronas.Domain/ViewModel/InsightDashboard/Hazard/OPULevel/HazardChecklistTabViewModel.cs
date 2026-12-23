using System;

namespace Petronas.Domain.ViewModel
{
    public class HazardChecklistTabViewModel
    {
        public Guid? ChecklistId { get; set; }
        public string Organization { get; set; }
        public int Count { get; set; }
    }
}
