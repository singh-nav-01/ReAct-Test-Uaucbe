using Petronas.Core.Common;
using Petronas.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel.ExternalService
{
    public class AbrPotentialZetoViolationModel
    {
        //public PaginatedResult<AbrPotentialZetoViolationItemModel> Data { get; set; }
        public DateTime? LastUpdatedAt { get; set; }
        public List<AbrPotentialZetoViolationGroupItemModel> Data { get; set; }
    }

    public class AbrPotentialZetoViolationGroupItemModel
    {
        public string Bu { get; set; }
        public bool IsZeto { get; set; }
        public string HazardClassification { get; set; }
        public int Count { get; set; }
        public bool? StopWork { get; set; }
        public DateTime? LastUpdatedAt { get; set; }
    }

    public class AbrPotentialZetoViolationRawDataModel
    {
        public string Bu { get; set; }
        public bool IsZeto { get; set; }
        public bool IsSafeAct { get; set; }
        public bool IsUnsafeAct { get; set; }
        public bool IsUnsafeCondition { get; set; }
        public int Count { get; set; }
        public bool? StopWork { get; set; }
        public DateTime? LastUpdatedAt { get; set; }
    }

    public class AbrPotentialZetoViolationItemModel
    {
        public string Id { get; set; }

        public DateTime? Date { get; set; }

        public string Site { get; set; }

        public string Category
        {
            get
            {
                if (!string.IsNullOrEmpty(ParentChecklistNames))
                {
                    var lstParentChecklistName = ParentChecklistNames.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries).Distinct().ToArray();
                    return string.Join(", ", lstParentChecklistName);
                }

                return null;
            }
        }

        public string ParentChecklistNames { get; set; }

        public string Observation { get; set; }

        [DataMember(Name = "observer")]
        public ObserverViewModel Observer
        {
            get
            {
                if (this.TypeOfSubmission == Constant.UAUC.SubmitReportType.SubmitOwnReport)
                    return ObserverInsertedBy;

                if (this.ObserverReporterId != null)
                    return this.ObserverReporterId;

                return ObserverReporter;
            }
        }
        public string TypeOfSubmission { get; set; }
        public ObserverViewModel ObserverInsertedBy { get; set; }
        public ObserverViewModel ObserverReporterId { get; set; }
        public ObserverViewModel ObserverReporter { get; set; }
        public ZetoViolationModel ZetoViolation { get; set; }

        public string ZetoViolationName
        {
            get
            {
                if (ZetoViolation != null)
                    return ZetoViolation.Name;

                return string.Empty;
            }
        }
        public string Bu { get; set; }
        public string HazardClassification { get; set; }
        public bool? StopWork { get; set; }
        public bool IsZeto { get; set; }
        public string Opu { get; set; }
        public Guid? BuId { get; set; }
        public Guid? OpuId { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string LocationName { get; set; }
        public Guid? LocationId { get; set; }
        public string StopWorkCategory { get; set; }
    }

    public class AbrPotentialZetoViolationSearchDto : UAUCInsightSearchDto
    {
        public string HazardClassification { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string LocationName { get; set; }
    }
}
