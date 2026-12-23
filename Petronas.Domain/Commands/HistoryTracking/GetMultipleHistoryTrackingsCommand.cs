using Petronas.Domain.ViewModel;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.HistoryTracking
{
    public class GetMultipleHistoryTrackingsCommand : SearchCommand
    {
        public List<WorkflowHistoryTrackingModel> ListModels { get; set; }
    }
}