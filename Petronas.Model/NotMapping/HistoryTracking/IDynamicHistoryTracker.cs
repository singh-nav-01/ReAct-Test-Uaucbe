namespace Petronas.Model.NotMapping.HistoryTracking
{
    public interface IDynamicHistoryTracker
    {
        string ReferenceNo { get; set; }
        string SubReferenceNo { get; set; }
        string PropertyName { get; set; }
    }
}