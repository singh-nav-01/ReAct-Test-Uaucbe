using Petronas.Model.Entities;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Models
{
    public class BaseFilterExportExcelModel : BaseExportExcelModel, IExportExcelFilter
    {
        public IEnumerable<Guid?> ParentChecklistIds { get; set; } //GetHazardCategoryTablesHandler

        public int? Rid { get; set; } // ExportExcelNearRepeatHandler
        public byte? Duplicate { get; set; } // ExportExcelNearRepeatHandler

        public bool? PoorQuality { get; set; } // ExportExcelQualityCheckingHandler

        public bool IsUnsafeAct { get; set; } // ExportExcelStopWorkHandler
        public bool IsUnsafeCondition { get; set; } // ExportExcelStopWorkHandler
        public bool IsSafeAct { get; set; } // ExportExcelStopWorkHandler
        public Guid? LevelId { get; set; } // ExportExcelStopWorkHandler
        public Guid? SwaCategoryId { get; set; } // ExportExcelStopWorkHandler
        public bool? PtwRelated { get; set; } // ExportExcelStopWorkHandler

        public IEnumerable<ActionItem> SubmittedActionItems { get; set; } // ExportExcelUAUCByLevelHandler
        public bool HasActionItem { get; set; } // ExportExcelUAUCByLevelHandler

        public bool IsActiveMisc { get; set; } //ExportExcelMultySheetZetoHandler
        public Guid? PotentialZetoId { get; set; } //ExportExcelMultySheetZetoHandler
        public bool? IsHideForUAUC { get; set; } //ExportExcelMultySheetZetoHandler

        public string ActivityNames { get; set; } //ExportExcelTopActivitiesHandler
        public string LopcCategory { get; set; }
        public string LopcSubcategories { get; set; } //ExportExcelPotentialIncidentHandler
        public string FireCategory { get; set; } //ExportExcelPotentialIncidentHandler
        public string FireCauses { get; set; } //ExportExcelPotentialIncidentHandler
        public bool IsWFH { get; set; } //ExportExcelPotentialIncidentHandler
        public bool IsStaff { get; set; }
        public string CompanyOid { get; set; }
        public Guid? SponsoringDepartmentId { get; set; }
        public Guid? SubDepartmentId { get; set; }
        public string AiscObservationSource { get; set; }
    }
}
