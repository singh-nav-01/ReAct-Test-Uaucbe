using System.Collections.Generic;
using System.Linq;

namespace Petronas.Domain.ViewModel
{
    public class UAUCByLevelViewModel
    {
        public UAUCByLevelViewModel()
        {
            Items = new List<List<UAUCByLevelModel>>();
        }

        public int MaxValue
        {
            get
            {
                if (Items.Any() && Items.Any(d => d.Any()))
                    return Items.SelectMany(d => d).Max(d => d.Value);

                return 0;
            }
        }
        public List<List<UAUCByLevelModel>> Items { get; set; }
    }

    public class UAUCByLevelModel
    {
        public string Name { get; set; }
        public int Value { get; set; }
    }
}
