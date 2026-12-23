using System.Collections.Generic;

namespace Petronas.Domain.ViewModel
{
    public class StopWorkAuthoritiesViewModel
    {
        public StopWorkAuthoritiesViewModel()
        {
            Labels = new List<string>();
            Datasets = new List<int>();
        }

        public int Total { get; set; }
        public List<string> Labels { get; set; }
        public List<int> Datasets { get; set; }
    }
}
