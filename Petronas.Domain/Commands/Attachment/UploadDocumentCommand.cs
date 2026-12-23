using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.Attachment
{
    public class UploadDocumentCommand : ICommand
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public string FileName { get; set; }
        public string FileExtension { get; set; }
        public string FileType { get; set; }
        public byte[] FileData { get; set; }
        public bool IsDeletable { get; set; }
        public Guid? ReferenceId { get; set; }

        public string ReferenceType { get; set; }
    }
}
