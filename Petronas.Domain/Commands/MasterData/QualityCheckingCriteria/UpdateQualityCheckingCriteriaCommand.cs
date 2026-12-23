using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands
{
    public class UpdateQualityCheckingCriteriaCommand
    {
        public UpdateQualityCheckingCriteriaCommand()
        {
            ListQualityCheckingCriteria = new List<string>();
        }

        public Guid BuId { get; set; }
        public List<string> ListQualityCheckingCriteria { get; set; }
    }
}
