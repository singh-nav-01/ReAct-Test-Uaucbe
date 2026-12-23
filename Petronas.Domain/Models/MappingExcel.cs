using System;

namespace Petronas.Domain.Models
{
    public class MappingExcel
    {
        public string HeaderName { get; set; }
        public string PropertyName { get; set; }
        public Type Type { get; set; }

        private int _columnIndex = -1;
        public int ColumnIndex
        {
            get { return this._columnIndex; }
            set { this._columnIndex = value; }
        }
    }
}
