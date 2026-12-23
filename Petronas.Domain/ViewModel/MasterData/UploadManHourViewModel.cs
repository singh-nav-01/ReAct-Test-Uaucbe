using System.IO;

namespace Petronas.Domain.ViewModel.MasterData
{
    public class UploadManHourViewModel
    {
        public int SuccessRecords { get; set; }
        public int FailedRecords { get; set; }
        public string FileName { get; set; }
        public Stream FileStream { get; set; }
    }
}
