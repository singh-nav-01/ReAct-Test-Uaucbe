using ClosedXML.Excel;

namespace Petronas.Domain.Models
{
    public class LocationStructureRowModel
    {
        #region Properties

        public string ParentLocationName { get; set; }

        public string ChildLocationName { get; set; }

        public string Type { get; set; }

        public string[] EndorserEmailAddresses { get; set; }

        public bool? IsProcessArea { get; set; }

        public IXLRow Row { get; set; }

        #endregion
    }
}