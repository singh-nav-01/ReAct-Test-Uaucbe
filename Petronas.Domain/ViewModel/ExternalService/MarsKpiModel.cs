using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel.ExternalService
{
    public class MarsKpiModel
    {
        public MarsKpiModel()
        {

            Kpis = new List<MarsKpiItemModel>();
        }

        public List<MarsKpiItemModel> Kpis { get; set; }
    }

    public class MarsKpiItemModel
    {
        public string InternalName { get; set; }
        public decimal Value { get; set; }
        [DataMember]
        public string LastUpdatedAt
        {
            get;set;
        }
        [JsonIgnore]
        public DateTime? LastUpdatedAtDateTime { get; set; }
        public List<MarsKpiReferenceItemModel> ReferenceIds { get; set; }
        public string UpdatedBy {  get; set; }
        public string Remarks { get; set; }
    }

    public class MarsKpiReferenceItemModel
    {
        public Guid? Id { get; set; }
        public DateTime LastUpdatedAt { get; set; }
        public List<MarsKpiRefecenceItemPropertyModel> Properties { get; set; }
        public string UpdatedBy { get; set; }
        public string Remarks { get; set; }
    }

    public class MarsKpiRefecenceItemPropertyModel
    {
        public string SubFieldName { get; set; }
        public string SubFieldType { get; set; }
        public string SubFieldValue { get; set; }
    }
}
