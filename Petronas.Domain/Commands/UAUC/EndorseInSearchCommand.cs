using Petronas.Domain.ViewModel.UAUC;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.UAUC
{
    public class EndorseInSearchCommand
    {
        public List<UaucReportForEndorserModel> Items { get; set; }
    }
}
