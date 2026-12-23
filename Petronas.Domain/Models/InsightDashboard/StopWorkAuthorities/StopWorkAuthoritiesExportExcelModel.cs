using Petronas.Core.Helpers.CustomAttributes;

namespace Petronas.Domain.Models
{
    public class StopWorkAuthoritiesExportExcelModel : BaseExportExcelModel
    {
        public bool? PtwRelated { set; get; }

        [ExcelHeader("PTW Related", 85)]
        public bool PtwRelatedDisplay
        {
            get
            {
                return PtwRelated == true ? true : false;
            }
        }
    }
}
