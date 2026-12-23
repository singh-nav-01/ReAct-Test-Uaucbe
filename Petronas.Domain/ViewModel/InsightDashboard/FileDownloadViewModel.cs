using System.IO;

namespace Petronas.Domain.ViewModel
{
    public class FileDownloadViewModel
    {
        public string FileName { get; set; }
        public Stream FileStream { get; set; }
    }
}
