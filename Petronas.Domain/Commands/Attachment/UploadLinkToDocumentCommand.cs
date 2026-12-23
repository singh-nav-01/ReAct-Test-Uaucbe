using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.Attachment
{
    public class UploadLinkToDocumentCommand : ICommand
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public string URL { get; set; }
        public Guid? ReferenceId { get; set; }
    }
}
