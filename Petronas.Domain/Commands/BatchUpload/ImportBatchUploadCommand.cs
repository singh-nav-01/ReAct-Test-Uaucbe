using ApiMultiPartFormData.Models;
using Petronas.Core.Command;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.BatchUpload
{
    public class ImportBatchUploadCommand : ICommand
    {
        public HttpFile Attachment { get; set; }
        public List<Guid> LocationIds { get; set; } = new List<Guid>();
    }
}
