using Petronas.Core.Helpers;
using System;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class ZetoTabByCategoryViewModel
    {
        [DataMember(Name = "potentialZetoId")]
        public Guid PotentialZetoId { get; set; }

        [DataMember(Name = "potentialZetoDescription")]
        public string PotentialZetoDescription { get; set; }

        private string _potentialZetoImageUrl;
        [DataMember(Name = "potentialZetoImageUrl")]
        public string PotentialZetoImageUrl
        {
            get
            {
                if (_potentialZetoImageUrl == null)
                {
                    string serverApiUrl = CommonHelper.GetServerApiUrl();
                    _potentialZetoImageUrl = string.Format("{0}/api/v1/images/preview/UAUCAnalyticZeto/{1}/Image", serverApiUrl, PotentialZetoId);
                }

                return _potentialZetoImageUrl;
            }
        }

        [DataMember(Name = "count")]
        public int Count { get; set; }
    }
}
