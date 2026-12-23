using System.Data;

namespace Petronas.Core.Model
{
    public class DataColumnWithOrder
    {
        public DataColumn Column { get; set; }
        public string PropertyName { get; set; }
        public int Order { get; set; }
    }
}
