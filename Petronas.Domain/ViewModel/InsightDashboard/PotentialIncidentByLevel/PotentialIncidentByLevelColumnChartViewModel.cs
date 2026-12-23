using System.Collections.Generic;

namespace Petronas.Domain.ViewModel
{
    public class PotentialIncidentByLevelColumnChartViewModel
    {
        public PotentialIncidentByLevelColumnChartViewModel()
        {
            Labels = new List<string>();
            Items = new List<PotentialIncidentByLevelColumnChartModel>();
        }

        public List<string> Labels { get; set; }
        public List<PotentialIncidentByLevelColumnChartModel> Items { get; set; }
    }

    public class PotentialIncidentByLevelColumnChartModel
    {
        public PotentialIncidentByLevelColumnChartModel()
        {
            Data = new List<double>();
        }

        public string Name { get; set; }
        public string Color { get; set; }
        public List<double> Data { get; set; }
    }
}
