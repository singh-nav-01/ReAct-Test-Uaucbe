namespace Petronas.Model.NotMapping.HistoryTracking
{
    public interface IHistoryTracker
    {
        string ObjectName { get; }
        IHistoryTracker ParentObject { get; }
    }
}
