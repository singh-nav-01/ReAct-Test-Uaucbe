using System;

namespace Petronas.Domain.Commands
{
    public class TrendSpikeJobCommand
    {
        public int job_id { get; set; }
        public NotebookParams notebook_params { get; set; }
    }

    public class NotebookParams
    {
        public string Date1 { get; set; }
        public string Date2 { get; set; }
        public Guid ParentChecklistId { get; set; }
        public Guid LocationId { get; set; }
    }
}
