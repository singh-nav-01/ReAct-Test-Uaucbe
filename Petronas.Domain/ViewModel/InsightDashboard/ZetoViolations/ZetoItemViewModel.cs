using Petronas.Core.Helpers;
using Petronas.Core.Helpers.CustomAttributes;
using System;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class ZetoItemViewModel : BaseDataTableViewModel
    {
        [DataMember(Name = "zetoViolation")]
        public ZetoViolationModel ZetoViolation { get; set; }

        [ExcelHeader("Zeto Violation")]
        public string ZetoViolationName
        {
            get
            {
                if (ZetoViolation != null)
                    return ZetoViolation.Name;

                return string.Empty;
            }
        }

        public Guid? BuId { get; set; }
        public Guid? OpuId { get; set; }
        public Guid? LocationId { get; set; }
    }

    [DataContract]
    public class ZetoViolationModel
    {
        public Guid? Id { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        public bool HasMiscZetoImage { get; set; }
        public bool IsMisc { get; set; }

        private string _imageUrl;
        [DataMember(Name = "imageUrl")]
        public string ImageUrl
        {
            get
            {
                if (_imageUrl == null && Id != null)
                {
                    string serverApiUrl = CommonHelper.GetServerApiUrl();
                    if (this.IsMisc && this.HasMiscZetoImage)
                    {
                        _imageUrl = string.Format("{0}/api/v1/images/preview/UAUCAnalyticZeto/{1}/MiscImage", serverApiUrl, Id);
                    }
                    else
                        _imageUrl = string.Format("{0}/api/v1/images/preview/UAUCAnalyticZeto/{1}/Image", serverApiUrl, Id);
                }

                return _imageUrl;
            }
        }
    }
}
