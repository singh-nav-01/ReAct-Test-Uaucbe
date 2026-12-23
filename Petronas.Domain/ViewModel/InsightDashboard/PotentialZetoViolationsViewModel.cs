using Petronas.Core.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class PotentialZetoViolationsViewModel
    {
        public PotentialZetoViolationsViewModel()
        {
            Items = new List<PotentialZetoViolationsModel>();
        }

        [DataMember(Name = "total")]
        public int Total { get; set; }

        [DataMember(Name = "maxValue")]
        public int MaxValue
        {
            get
            {
                if (Items.Any())
                    return Items.Max(d => d.Total);

                return 0;
            }
        }

        [DataMember(Name = "items")]
        public IEnumerable<PotentialZetoViolationsModel> Items { get; set; }
    }

    [DataContract]
    public class PotentialZetoViolationsModel
    {
        [DataMember(Name = "potentialZetoId")]
        public Guid? PotentialZetoId { get; set; }

        private string _imageUrl;
        [DataMember(Name = "imageUrl")]
        public string ImageUrl
        {
            get
            {
                if (_imageUrl == null)
                {
                    string serverApiUrl = CommonHelper.GetServerApiUrl();
                    if (this.IsMisc && this.HasMiscZetoImage)
                    {
                        _imageUrl = string.Format("{0}/api/v1/images/preview/UAUCAnalyticZeto/{1}/MiscImage", serverApiUrl, PotentialZetoId);
                    }
                    else
                        _imageUrl = string.Format("{0}/api/v1/images/preview/UAUCAnalyticZeto/{1}/Image", serverApiUrl, PotentialZetoId);
                }

                return _imageUrl;
            }
        }

        public bool HasImage { get; set; }
        public bool IsMisc { get; set; }
        public bool HasMiscZetoImage { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "total")]
        public int Total { get; set; }
    }
}
