using Petronas.Domain.ViewModel;

namespace Petronas.Domain.Commands.HistoryTracking
{
    public class GetHistoryTrackingsCommand : SearchCommand
    {
        public WorkflowHistoryTrackingModel Model { get; set; }
    }
}