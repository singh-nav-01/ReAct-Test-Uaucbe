using System;

namespace Petronas.Domain.ViewModel
{
    public class HazardParentChecklistTab
    {
        public Guid? ParentChecklistId { get; set; }
        public string Organization { get; set; }
        public int Count { get; set; }
    }
}
