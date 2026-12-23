using System;

namespace Petronas.Domain.Commands
{
    public class LeiaDashboardBaseCommand
    {
        public DateTime? EndDate { get; set; }
        public string Opu { get; set; }
        public string Location { get; set; }
    }

    public class LeiaDashboardAiiraBaseCommand
    {
        public DateTime? EndDate { get; set; }
        public string Opu { get; set; }
        public string Location { get; set; }

    }
}
