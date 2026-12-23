using Petronas.Core.Helpers;
using System;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel.StatisticDashboard
{
    [DataContract]
    public class BaseDataTableViewModel
    {
        public Guid Id { get; set; }

        [DataMember(Name = "referenceNo")]
        public string ReferenceNo { get; set; }

        [DataMember(Name = "date")]
        public DateTime? Date { get; set; }

        [DataMember(Name = "site")]
        public string Site { get; set; }

        [DataMember(Name = "category")]
        public string Category { get; set; }

        [DataMember(Name = "observation")]
        public string Observation { get; set; }

        [DataMember(Name = "observer")]
        public ObserverViewModel Observer { get; set; }

        [DataMember(Name = "action")]
        public string Action { get; set; }
    }

    [DataContract]
    public class ObserverViewModel
    {
        public Guid UserId { get; set; }
        public bool HasImage { get; set; }

        private string _imageUrl;
        [DataMember(Name = "imgUrl")]
        public string ImgUrl
        {
            get
            {
                if (_imageUrl == null && HasImage && UserId != Guid.Empty)
                {
                    string serverApiUrl = CommonHelper.GetServerApiUrl();
                    _imageUrl = string.Format("{0}/api/v1/images/preview/AspNetUsers/{1}/ThumbnailPhoto", serverApiUrl, UserId);
                }

                return _imageUrl;
            }
        }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "organization")]
        public string Organization { get; set; }
    }

}
