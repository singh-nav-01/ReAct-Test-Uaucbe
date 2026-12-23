using Petronas.Core.ViewModel;
using System;

namespace Petronas.Domain.ViewModel.Attachment
{
    public class AttachmentViewModel : BaseGetViewModel
    {
        public string DocumentName { get; set; }
        public string DocumentType { get; set; }
        public string FileName { get; set; }
        public string Url { get; set; }
        public byte[] ContentFile { get; set; }
        public string FileType { get; set; }
        public bool IsDeletable { get; set; }
        public string ReferenceType { get; set; }
        public Guid? ReferenceId { get; set; }
    }
}
