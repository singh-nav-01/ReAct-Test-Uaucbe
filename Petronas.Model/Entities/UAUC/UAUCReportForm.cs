using System;

namespace Petronas.Model.Entities
{

    public class UAUCReportForm
    {
        public string TypeOfSubmission { get; set; }

        public string Reporter { get; set; }

        public DateTime ObservationDateTime { get; set; }

        public Guid? LocationId { get; set; }

        public string ExactLocation { get; set; }

        public string Observation { get; set; }

        public string CorrectionImmediateAction { get; set; }

        public string HazardClassification { get; set; }

        public string EndorserUserName { get; set; }


        #region "additional default value"
        public string Categories { get; set; }


        #endregion
    }

    public class FileInfo
    {
        public string Filename { get; set; }
        public string FileContent { get; set; }
        public string FileExt { get; set; }
        public string UpdatedBy { get; set; }

    }
}