using System;
using System.Collections.Generic;
using System.Linq;

namespace Petronas.Domain.ViewModel
{
    public class HazardByTypeViewModel
    {
        public HazardByTypeViewModel()
        {
            Items = new List<HazardByTypeModel>();
        }

        public int TotalCount { get; set; }

        public int MaxValue
        {
            get
            {
                if (Items.Any())
                    return Items.Max(d => d.Value);

                return 0;
            }
        }

        public List<HazardByTypeModel> Items { get; set; }
    }

    public class HazardByTypeModel
    {
        public Guid? ParentChecklistId { get; set; }
        public string Name { get; set; }
        public int Value { get; set; }
    }
}
