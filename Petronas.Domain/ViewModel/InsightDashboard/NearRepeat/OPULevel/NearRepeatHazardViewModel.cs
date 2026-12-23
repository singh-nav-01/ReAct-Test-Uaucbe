using System;
using System.Collections.Generic;
using System.Linq;

namespace Petronas.Domain.ViewModel
{
    public class NearRepeatHazardViewModel
    {
        public NearRepeatHazardViewModel()
        {
            Items = new List<List<NearRepeatHazardColumnChartForOpuModel>>();
        }

        public int MaxValue
        {
            get
            {
                if (Items.Any())
                    return Items.Max(d => d.Max(c => c.Value));

                return 0;
            }
        }

        public List<List<NearRepeatHazardColumnChartForOpuModel>> Items { get; set; }
    }

    public class NearRepeatHazardColumnChartForOpuModel
    {
        public Guid? Id { get; set; }
        public string Name { get; set; }
        public int Value { get; set; }
    }
}
