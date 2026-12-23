using System;

namespace Petronas.Core.Helpers.CustomAttributes
{
    public class ExcelHeaderAttribute : Attribute
    {
        private readonly string _headerName;
        public string HeaderName
        {
            get { return this._headerName; }
        }

        private readonly int _order;
        public int Order
        {
            get { return this._order; }
        }

        public ExcelHeaderAttribute(string headerName)
        {
            this._headerName = headerName;
        }

        public ExcelHeaderAttribute(string headerName, int order)
        {
            this._headerName = headerName;
            this._order = order;
        }
    }
}
