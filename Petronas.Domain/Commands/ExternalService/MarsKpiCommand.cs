using Petronas.Core.Command;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.ExternalService
{
    public class MarsKpiCommand : ICommand
    {
        public string AccessKey { get; set; }
        public Guid EnterpriseId { get; set; }
        public Guid? LocationId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public List<string> InternalNames { get; set; }
    }
}
