namespace Petronas.Workflow.UAUC.Models
{
    public class EmailReportModel
    {
        public string ReportNo { get; set; }
        public string ReportUrl { get; set; }
        public string ReceiverEmail { get; set; }
        public string RCDFocalPerson { get; set; }
        public string RevertedPerson { get; set; }
        public string FacilityFocalPerson { get; set; }
        public string ReasonForRevert { get; set; }
        public string Tab { get; set; }
    }
}
