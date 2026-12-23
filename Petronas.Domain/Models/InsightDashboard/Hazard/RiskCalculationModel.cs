using System;

namespace Petronas.Domain.Models
{
    public class RiskCalculationModel
    {
        public Guid OpuId { get; set; }

        public Guid? LocationId { get; set; }

        public DateTime Date { get; set; }

        public int? Count { get; set; }

        public float? Day30MA { get; set; }

        public float? Day30STD { get; set; }

        public float? LowerBand { get; set; }

        public float? UpperBand { get; set; }

        public int? Change { get; set; }

        public int? Above { get; set; }

        public int? High { get; set; }

        public int? Risk { get; set; }

        public string ChecklistName { get; set; }
        public string ParentChecklistName { get; set; }
    }
}