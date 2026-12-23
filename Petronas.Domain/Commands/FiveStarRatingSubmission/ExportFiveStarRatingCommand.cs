using Petronas.Domain.ViewModel;
using System.Collections.Generic;

namespace Petronas.Domain.Commands
{
    public class ExportFiveStarRatingCommand : SearchCommand
    {
        public List<FiveStarRatingSubmissionViewModel> Items { get; set; }
    }
}
