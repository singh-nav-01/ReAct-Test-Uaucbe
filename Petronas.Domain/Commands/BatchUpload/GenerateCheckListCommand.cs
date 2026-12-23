using Petronas.Core.Command;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.BatchUpload
{
    public class GenerateChecklistCommand : ICommand
    {
        public List<Guid> LocationIds { get; set; }
    }
}
