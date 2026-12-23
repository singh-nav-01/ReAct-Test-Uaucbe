using System;
using System.Collections.Generic;
using System.Linq;

namespace Petronas.Domain.ViewModel
{
    public class HazardSubCategoryByTypeViewModel
    {
        public HazardSubCategoryByTypeViewModel()
        {
            Items = new List<HazardSubCategoryByTypeModel>();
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

        public List<HazardSubCategoryByTypeModel> Items { get; set; }
    }

    public class HazardSubCategoryByTypeModel
    {
        public Guid? ChecklistId { get; set; }
        public string Name { get; set; }
        public int Value { get; set; }
    }
}
