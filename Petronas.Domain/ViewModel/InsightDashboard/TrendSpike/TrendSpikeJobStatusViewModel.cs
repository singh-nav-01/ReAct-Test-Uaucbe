namespace Petronas.Domain.ViewModel
{
    public class TrendSpikeJobStatusViewModel
    {
        public TrendSpikeJobState state { get; set; }
    }

    public class TrendSpikeJobState
    {
        public string life_cycle_state { get; set; }
        public string result_state { get; set; }
        public string state_message { get; set; }
    }
}
