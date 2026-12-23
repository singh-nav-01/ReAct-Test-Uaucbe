using System.IO;

namespace Petronas.Domain.ViewModel.UAUC
{
    public class ExportUaucReportViewModel
    {
        public string FileName { get; set; }
        public byte[] Content { get; set; }
    }

    public class ExportUaucReportStreamViewModel
    {
        public string FileName { get; set; }
        public Stream FileStream { get; set; }
    }

    public class UaucClassificationChecklistDataModel
    {
        public string ReportNo { get; set; }

        public string ClassificationChecklist { get; set; }
    }
}