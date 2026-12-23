using Petronas.Core.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Petronas.Domain.ViewModel
{
    public class TotalUAUCViewModel
    {
        public TotalUAUCViewModel()
        {
            Items = new List<TotalUAUCModel>();
        }

        public int Total { get; set; }

        public double AverageValue { get; set; }

        public List<string> Labels
        {
            get
            {
                if (Items.Any())
                    return Items.Where(d => d.IsShow).Select(d => d.Date.ToString(Constant.UAUCInsight.DateMonthFormat)).ToList();
                return new List<string>();
            }
        }

        public List<int> Datasets
        {
            get
            {
                if (Items.Any())
                    return Items.Where(d => d.IsShow).Select(d => d.Value).ToList();
                return new List<int>();
            }
        }

        public List<TotalUAUCModel> Items { get; set; }
    }

    public class TotalUAUCModel
    {
        public DateTime Date { get; set; }
        public int Value { get; set; }
        public bool IsShow { get; set; }
    }
}
