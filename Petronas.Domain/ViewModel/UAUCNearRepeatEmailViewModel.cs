using System;

namespace Petronas.Domain.ViewModel
{
    public class UAUCNearRepeatEmailViewModel
    {
        #region Properties

        public string ReportNo { get; set; }
        public string DateTime { get; set; }

        public string LocationName { get; set; }

        public string Category { get; set; }

        public string Observation { get; set; }

        public string Observer { get; set; }

        public string CorrectImmediateAction { get; set; }

        public Guid? LocationId { get; set; }

        public string SuperiorEmail { get; set; }

        public string ReporterEmail { get; set; }

        public string ReporterId { get; set; }

        #endregion
    }
}
