namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class RemoveAllBussinessTable : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.CentralMonthlyReportData", "CentralMonthlyReportSubSectionId", "dbo.CentralMonthlyReportSubSection");
            DropForeignKey("dbo.CentralMonthlyReportMember", "CentralMonthlyReportId", "dbo.CentralMonthlyReport");
            DropForeignKey("dbo.CentralMonthlyReportMember", "CentralReportMemberId", "dbo.CentralReportMember");
            DropForeignKey("dbo.CentralReportMember", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralReportMember", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralMonthlyReportMember", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralMonthlyReportMember", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralMonthlyReportSection", "CentralMonthlyReportId", "dbo.CentralMonthlyReport");
            DropForeignKey("dbo.CentralMonthlyReport", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralMonthlyReport", "MdLocationId", "dbo.MDLocation");
            DropForeignKey("dbo.CentralMonthlyReport", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralMonthlyReportSubSection", "CentralMonthlyReportSectionId", "dbo.CentralMonthlyReportSection");
            DropForeignKey("dbo.CentralMonthlyReportSection", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralMonthlyReportSection", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralMonthlyReportSubSection", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralMonthlyReportSubSection", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralMonthlyReportData", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.CentralMonthlyReportData", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportData", "FacilityMonthlyReportSubSectionId", "dbo.FacilityMonthlyReportSubSection");
            DropForeignKey("dbo.FacilityMonthlyReportSection", "FacilityMonthlyReportId", "dbo.FacilityMonthlyReport");
            DropForeignKey("dbo.FacilityMonthlyReport", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReport", "LocationId", "dbo.MDLocation");
            DropForeignKey("dbo.FacilityMonthlyReport", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportSubSection", "FacilityMonthlyReportSectionId", "dbo.FacilityMonthlyReportSection");
            DropForeignKey("dbo.FacilityMonthlyReportSection", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportSection", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportSubSection", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportSubSection", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportData", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportData", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportDataTemplate", "FacilityMonthlyReportSubSectionTemplateId", "dbo.FacilityMonthlyReportSubSectionTemplate");
            DropForeignKey("dbo.FacilityMonthlyReportSubSectionTemplate", "FacilityMonthlyReportSectionTemplateId", "dbo.FacilityMonthlyReportSectionTemplate");
            DropForeignKey("dbo.FacilityMonthlyReport", "FacilityMonthlyReportTemplateId", "dbo.FacilityMonthlyReportTemplate");
            DropForeignKey("dbo.FacilityMonthlyReportSectionTemplate", "FacilityMonthlyReportTemplateId", "dbo.FacilityMonthlyReportTemplate");
            DropForeignKey("dbo.FacilityMonthlyReportTemplate", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportTemplate", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportSectionTemplate", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportSectionTemplate", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportSubSectionTemplate", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportSubSectionTemplate", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportDataTemplate", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FacilityMonthlyReportDataTemplate", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RCDMonthlyReportData", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RCDMonthlyReportSubSection", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RCDMonthlyReportData", "RCDMonthlyReportSubSectionId", "dbo.RCDMonthlyReportSubSection");
            DropForeignKey("dbo.RCDMonthlyReportSection", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RCDMonthlyReport", "CentralReportMemberId", "dbo.CentralReportMember");
            DropForeignKey("dbo.RCDMonthlyReport", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RCDMonthlyReport", "LocationId", "dbo.MDLocation");
            DropForeignKey("dbo.RCDMonthlyReportLocation", "FacilityMonthlyReportId", "dbo.FacilityMonthlyReport");
            DropForeignKey("dbo.RCDMonthlyReportLocation", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RCDMonthlyReportLocation", "RCDMonthlyReportId", "dbo.RCDMonthlyReport");
            DropForeignKey("dbo.RCDMonthlyReportLocation", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RCDMonthlyReportSection", "RCDMonthlyReportId", "dbo.RCDMonthlyReport");
            DropForeignKey("dbo.RCDMonthlyReport", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RCDMonthlyReportSubSection", "RCDMonthlyReportSectionId", "dbo.RCDMonthlyReportSection");
            DropForeignKey("dbo.RCDMonthlyReportSection", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RCDMonthlyReportSubSection", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RCDMonthlyReportData", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RegulatoryNonCompliance", "FacilityMonthlyReportId", "dbo.FacilityMonthlyReport");
            DropForeignKey("dbo.RegulatoryNonCompliance", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.RegulatoryNonCompliance", "UpdatedById", "dbo.AspNetUsers");
            DropIndex("dbo.CentralMonthlyReportData", new[] { "CentralMonthlyReportSubSectionId" });
            DropIndex("dbo.CentralMonthlyReportData", new[] { "FieldName" });
            DropIndex("dbo.CentralMonthlyReportData", new[] { "IsDeleted" });
            DropIndex("dbo.CentralMonthlyReportData", new[] { "InsertedById" });
            DropIndex("dbo.CentralMonthlyReportData", new[] { "UpdatedById" });
            DropIndex("dbo.CentralMonthlyReportSubSection", new[] { "CentralMonthlyReportSectionId" });
            DropIndex("dbo.CentralMonthlyReportSubSection", new[] { "IsDeleted" });
            DropIndex("dbo.CentralMonthlyReportSubSection", new[] { "InsertedById" });
            DropIndex("dbo.CentralMonthlyReportSubSection", new[] { "UpdatedById" });
            DropIndex("dbo.CentralMonthlyReportSection", new[] { "CentralMonthlyReportId" });
            DropIndex("dbo.CentralMonthlyReportSection", new[] { "IsDeleted" });
            DropIndex("dbo.CentralMonthlyReportSection", new[] { "InsertedById" });
            DropIndex("dbo.CentralMonthlyReportSection", new[] { "UpdatedById" });
            DropIndex("dbo.CentralMonthlyReport", new[] { "MdLocationId" });
            DropIndex("dbo.CentralMonthlyReport", new[] { "ReportingPeriodMonth" });
            DropIndex("dbo.CentralMonthlyReport", new[] { "ReportingPeriodYear" });
            DropIndex("dbo.CentralMonthlyReport", new[] { "Status" });
            DropIndex("dbo.CentralMonthlyReport", new[] { "IsDeleted" });
            DropIndex("dbo.CentralMonthlyReport", new[] { "InsertedById" });
            DropIndex("dbo.CentralMonthlyReport", new[] { "UpdatedById" });
            DropIndex("dbo.CentralMonthlyReportMember", new[] { "CentralMonthlyReportId" });
            DropIndex("dbo.CentralMonthlyReportMember", new[] { "CentralReportMemberId" });
            DropIndex("dbo.CentralMonthlyReportMember", new[] { "IsDeleted" });
            DropIndex("dbo.CentralMonthlyReportMember", new[] { "InsertedById" });
            DropIndex("dbo.CentralMonthlyReportMember", new[] { "UpdatedById" });
            DropIndex("dbo.CentralReportMember", new[] { "IsDeleted" });
            DropIndex("dbo.CentralReportMember", new[] { "InsertedById" });
            DropIndex("dbo.CentralReportMember", new[] { "UpdatedById" });
            DropIndex("dbo.FacilityMonthlyReportData", new[] { "FacilityMonthlyReportSubSectionId" });
            DropIndex("dbo.FacilityMonthlyReportData", new[] { "InternalName" });
            DropIndex("dbo.FacilityMonthlyReportData", new[] { "IsDeleted" });
            DropIndex("dbo.FacilityMonthlyReportData", new[] { "InsertedById" });
            DropIndex("dbo.FacilityMonthlyReportData", new[] { "UpdatedById" });
            DropIndex("dbo.FacilityMonthlyReportSubSection", new[] { "FacilityMonthlyReportSectionId" });
            DropIndex("dbo.FacilityMonthlyReportSubSection", new[] { "IsDeleted" });
            DropIndex("dbo.FacilityMonthlyReportSubSection", new[] { "InsertedById" });
            DropIndex("dbo.FacilityMonthlyReportSubSection", new[] { "UpdatedById" });
            DropIndex("dbo.FacilityMonthlyReportSection", new[] { "FacilityMonthlyReportId" });
            DropIndex("dbo.FacilityMonthlyReportSection", new[] { "IsDeleted" });
            DropIndex("dbo.FacilityMonthlyReportSection", new[] { "InsertedById" });
            DropIndex("dbo.FacilityMonthlyReportSection", new[] { "UpdatedById" });
            DropIndex("dbo.FacilityMonthlyReport", new[] { "FacilityMonthlyReportTemplateId" });
            DropIndex("dbo.FacilityMonthlyReport", new[] { "LocationId" });
            DropIndex("dbo.FacilityMonthlyReport", new[] { "ReportingPeriodMonth" });
            DropIndex("dbo.FacilityMonthlyReport", new[] { "ReportingPeriodYear" });
            DropIndex("dbo.FacilityMonthlyReport", new[] { "Status" });
            DropIndex("dbo.FacilityMonthlyReport", new[] { "IsDeleted" });
            DropIndex("dbo.FacilityMonthlyReport", new[] { "InsertedById" });
            DropIndex("dbo.FacilityMonthlyReport", new[] { "UpdatedById" });
            DropIndex("dbo.FacilityMonthlyReportDataTemplate", new[] { "FacilityMonthlyReportSubSectionTemplateId" });
            DropIndex("dbo.FacilityMonthlyReportDataTemplate", new[] { "InternalName" });
            DropIndex("dbo.FacilityMonthlyReportDataTemplate", new[] { "IsDeleted" });
            DropIndex("dbo.FacilityMonthlyReportDataTemplate", new[] { "InsertedById" });
            DropIndex("dbo.FacilityMonthlyReportDataTemplate", new[] { "UpdatedById" });
            DropIndex("dbo.FacilityMonthlyReportSubSectionTemplate", new[] { "FacilityMonthlyReportSectionTemplateId" });
            DropIndex("dbo.FacilityMonthlyReportSubSectionTemplate", new[] { "IsDeleted" });
            DropIndex("dbo.FacilityMonthlyReportSubSectionTemplate", new[] { "InsertedById" });
            DropIndex("dbo.FacilityMonthlyReportSubSectionTemplate", new[] { "UpdatedById" });
            DropIndex("dbo.FacilityMonthlyReportSectionTemplate", new[] { "FacilityMonthlyReportTemplateId" });
            DropIndex("dbo.FacilityMonthlyReportSectionTemplate", new[] { "IsDeleted" });
            DropIndex("dbo.FacilityMonthlyReportSectionTemplate", new[] { "InsertedById" });
            DropIndex("dbo.FacilityMonthlyReportSectionTemplate", new[] { "UpdatedById" });
            DropIndex("dbo.FacilityMonthlyReportTemplate", new[] { "Name" });
            DropIndex("dbo.FacilityMonthlyReportTemplate", new[] { "IsDeleted" });
            DropIndex("dbo.FacilityMonthlyReportTemplate", new[] { "InsertedById" });
            DropIndex("dbo.FacilityMonthlyReportTemplate", new[] { "UpdatedById" });
            DropIndex("dbo.RCDMonthlyReportData", new[] { "RCDMonthlyReportSubSectionId" });
            DropIndex("dbo.RCDMonthlyReportData", new[] { "InternalName" });
            DropIndex("dbo.RCDMonthlyReportData", new[] { "IsDeleted" });
            DropIndex("dbo.RCDMonthlyReportData", new[] { "InsertedById" });
            DropIndex("dbo.RCDMonthlyReportData", new[] { "UpdatedById" });
            DropIndex("dbo.RCDMonthlyReportSubSection", new[] { "RCDMonthlyReportSectionId" });
            DropIndex("dbo.RCDMonthlyReportSubSection", new[] { "IsDeleted" });
            DropIndex("dbo.RCDMonthlyReportSubSection", new[] { "InsertedById" });
            DropIndex("dbo.RCDMonthlyReportSubSection", new[] { "UpdatedById" });
            DropIndex("dbo.RCDMonthlyReportSection", new[] { "RCDMonthlyReportId" });
            DropIndex("dbo.RCDMonthlyReportSection", new[] { "IsDeleted" });
            DropIndex("dbo.RCDMonthlyReportSection", new[] { "InsertedById" });
            DropIndex("dbo.RCDMonthlyReportSection", new[] { "UpdatedById" });
            DropIndex("dbo.RCDMonthlyReport", new[] { "CentralReportMemberId" });
            DropIndex("dbo.RCDMonthlyReport", new[] { "LocationId" });
            DropIndex("dbo.RCDMonthlyReport", new[] { "ReportingPeriodMonth" });
            DropIndex("dbo.RCDMonthlyReport", new[] { "ReportingPeriodYear" });
            DropIndex("dbo.RCDMonthlyReport", new[] { "Status" });
            DropIndex("dbo.RCDMonthlyReport", new[] { "IsDeleted" });
            DropIndex("dbo.RCDMonthlyReport", new[] { "InsertedById" });
            DropIndex("dbo.RCDMonthlyReport", new[] { "UpdatedById" });
            DropIndex("dbo.RCDMonthlyReportLocation", new[] { "FacilityMonthlyReportId" });
            DropIndex("dbo.RCDMonthlyReportLocation", new[] { "RCDMonthlyReportId" });
            DropIndex("dbo.RCDMonthlyReportLocation", new[] { "IsDeleted" });
            DropIndex("dbo.RCDMonthlyReportLocation", new[] { "InsertedById" });
            DropIndex("dbo.RCDMonthlyReportLocation", new[] { "UpdatedById" });
            DropIndex("dbo.RegulatoryNonCompliance", new[] { "FacilityMonthlyReportId" });
            DropIndex("dbo.RegulatoryNonCompliance", new[] { "IsDeleted" });
            DropIndex("dbo.RegulatoryNonCompliance", new[] { "InsertedById" });
            DropIndex("dbo.RegulatoryNonCompliance", new[] { "UpdatedById" });
            DropTable("dbo.CentralMonthlyReportData",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralMonthlyReportData_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.CentralMonthlyReportSubSection",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralMonthlyReportSubSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.CentralMonthlyReportSection",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralMonthlyReportSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.CentralMonthlyReport",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralMonthlyReport_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.CentralMonthlyReportMember",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralMonthlyReportMember_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.CentralReportMember",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralReportMember_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.FacilityMonthlyReportData",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportData_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.FacilityMonthlyReportSubSection",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportSubSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.FacilityMonthlyReportSection",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.FacilityMonthlyReport",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReport_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.FacilityMonthlyReportDataTemplate",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportDataTemplate_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.FacilityMonthlyReportSubSectionTemplate",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportSubSectionTemplate_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.FacilityMonthlyReportSectionTemplate",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportSectionTemplate_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.FacilityMonthlyReportTemplate",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportTemplate_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.RCDMonthlyReportData",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RCDMonthlyReportData_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.RCDMonthlyReportSubSection",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RCDMonthlyReportSubSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.RCDMonthlyReportSection",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RCDMonthlyReportSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.RCDMonthlyReport",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RCDMonthlyReport_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.RCDMonthlyReportLocation",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RCDMonthlyReportLocation_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.RegulatoryNonCompliance",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RegulatoryNonCompliance_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }

        public override void Down()
        {
            CreateTable(
                "dbo.RegulatoryNonCompliance",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    FacilityMonthlyReportId = c.Guid(nullable: false),
                    IsFineorCompound = c.Boolean(nullable: false),
                    TypeofNonCompliance = c.String(),
                    TypeofNonComplianceOtherSpecify = c.String(maxLength: 256),
                    Description = c.String(),
                    Authority = c.String(),
                    AuthorityOtherSpecify = c.String(maxLength: 255),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RegulatoryNonCompliance_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.RCDMonthlyReportLocation",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    LocationId = c.Guid(nullable: false),
                    FacilityMonthlyReportId = c.Guid(nullable: false),
                    RCDMonthlyReportId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RCDMonthlyReportLocation_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.RCDMonthlyReport",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    CentralReportMemberId = c.Guid(nullable: false),
                    ReportNo = c.String(nullable: false, maxLength: 256),
                    iHSEReferenceMonthlyNo = c.String(maxLength: 256),
                    iHSEReferenceQuarterlyNo = c.String(maxLength: 256),
                    LocationId = c.Guid(nullable: false),
                    ReportingPeriodMonth = c.Int(nullable: false),
                    ReportingPeriodYear = c.Int(nullable: false),
                    Status = c.String(nullable: false, maxLength: 128),
                    WorkflowInstanceId = c.Guid(nullable: false),
                    iHSEMonthlyId = c.String(maxLength: 256),
                    iHSEQuarterlyId = c.String(maxLength: 256),
                    IsMonthlyIntegrated = c.Boolean(),
                    IsQuarterlyIntegrated = c.Boolean(),
                    ApprovedBy = c.String(),
                    Remark = c.String(),
                    MDEnterpriseId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RCDMonthlyReport_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.RCDMonthlyReportSection",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    RCDMonthlyReportSectionTemplateId = c.Guid(nullable: false),
                    RCDMonthlyReportId = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 256),
                    Description = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RCDMonthlyReportSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.RCDMonthlyReportSubSection",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    RCDMonthlyReportSubSectionTemplateId = c.Guid(nullable: false),
                    RCDMonthlyReportSectionId = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 256),
                    Description = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    IsManHours = c.Boolean(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RCDMonthlyReportSubSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.RCDMonthlyReportData",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    RCDMonthlyReportDataTemplateId = c.Guid(nullable: false),
                    RCDMonthlyReportSubSectionId = c.Guid(nullable: false),
                    InternalName = c.String(nullable: false, maxLength: 256),
                    DisplayName = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    DataType = c.String(maxLength: 256),
                    OnshoreValue = c.Decimal(precision: 18, scale: 2),
                    OffshoreValue = c.Decimal(precision: 18, scale: 2),
                    OnshoreSystemValue = c.Decimal(precision: 18, scale: 2),
                    OffshoreSystemValue = c.Decimal(precision: 18, scale: 2),
                    MaxLength = c.Int(nullable: false),
                    IsRequired = c.Boolean(),
                    HasCompany = c.Boolean(),
                    HasContractor = c.Boolean(),
                    HasTotal = c.Boolean(),
                    HasSystemValue = c.Boolean(),
                    SystemValueWebService = c.String(),
                    IsReadyForApprove = c.Boolean(),
                    IsReverted = c.Boolean(),
                    IsReadyForReview = c.Boolean(),
                    RCDMonthlyReportId = c.Guid(nullable: false),
                    HasAvailableTooltip = c.Boolean(),
                    HasDisplaySameRow = c.Boolean(),
                    Tooltip = c.String(),
                    OtherTooltip = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_RCDMonthlyReportData_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.FacilityMonthlyReportTemplate",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 256),
                    Description = c.String(),
                    Status = c.String(nullable: false, maxLength: 128),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportTemplate_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.FacilityMonthlyReportSectionTemplate",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    FacilityMonthlyReportTemplateId = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 256),
                    Description = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportSectionTemplate_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.FacilityMonthlyReportSubSectionTemplate",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    FacilityMonthlyReportSectionTemplateId = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 256),
                    Description = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    IsManHours = c.Boolean(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportSubSectionTemplate_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.FacilityMonthlyReportDataTemplate",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    FacilityMonthlyReportSubSectionTemplateId = c.Guid(nullable: false),
                    InternalName = c.String(nullable: false, maxLength: 256),
                    DisplayName = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    DataType = c.String(maxLength: 256),
                    MaxLength = c.Int(nullable: false),
                    IsRequired = c.Boolean(),
                    HasCompany = c.Boolean(),
                    HasContractor = c.Boolean(),
                    HasTotal = c.Boolean(),
                    HasSystemValue = c.Boolean(),
                    HasDisplaySameRow = c.Boolean(),
                    IsSystemValueLableField = c.Boolean(),
                    SystemValueWebService = c.String(),
                    Tooltip = c.String(),
                    OtherTooltip = c.String(),
                    HasAvailableTooltip = c.Boolean(),
                    IsNotAvailable = c.Boolean(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportDataTemplate_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.FacilityMonthlyReport",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    FacilityMonthlyReportTemplateId = c.Guid(nullable: false),
                    ReportNo = c.String(nullable: false, maxLength: 256),
                    LocationId = c.Guid(nullable: false),
                    ReportingPeriodMonth = c.Int(nullable: false),
                    ReportingPeriodYear = c.Int(nullable: false),
                    Status = c.String(nullable: false, maxLength: 128),
                    SubmitedBy = c.Guid(),
                    VerifiedBy = c.Guid(),
                    RevertedBy = c.Guid(),
                    WorkflowInstanceId = c.Guid(nullable: false),
                    IsOnshore = c.Boolean(nullable: false),
                    Remark = c.String(),
                    PsmRemark = c.String(),
                    MDEnterpriseId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReport_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.FacilityMonthlyReportSection",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    FacilityMonthlyReportId = c.Guid(nullable: false),
                    FacilityMonthlyReportSectionTemplateId = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 256),
                    Description = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.FacilityMonthlyReportSubSection",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    FacilityMonthlyReportSectionId = c.Guid(nullable: false),
                    FacilityMonthlyReportSubSectionTemplateId = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 256),
                    Description = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportSubSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.FacilityMonthlyReportData",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    FacilityMonthlyReportDataTemplateId = c.Guid(nullable: false),
                    FacilityMonthlyReportSubSectionId = c.Guid(nullable: false),
                    InternalName = c.String(nullable: false, maxLength: 256),
                    DisplayName = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    DataType = c.String(maxLength: 256),
                    Value = c.Decimal(precision: 18, scale: 2),
                    SystemValue = c.Decimal(precision: 18, scale: 2),
                    HasDisplaySameRow = c.Boolean(),
                    MaxLength = c.Int(nullable: false),
                    IsRequired = c.Boolean(),
                    HasCompany = c.Boolean(),
                    HasContractor = c.Boolean(),
                    HasTotal = c.Boolean(),
                    HasSystemValue = c.Boolean(),
                    IsSystemValueLableField = c.Boolean(),
                    SystemValueWebService = c.String(),
                    IsReadyForReview = c.Boolean(),
                    IsReadyForApprove = c.Boolean(),
                    IsReverted = c.Boolean(),
                    DisplayInQuarterlyReport = c.String(maxLength: 256),
                    FacilityMonthlyReportId = c.Guid(nullable: false),
                    HasAvailableTooltip = c.Boolean(),
                    Tooltip = c.String(),
                    OtherTooltip = c.String(),
                    IsNotAvailable = c.Boolean(),
                    PIRemark = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FacilityMonthlyReportData_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.CentralReportMember",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 256),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralReportMember_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.CentralMonthlyReportMember",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    CentralMonthlyReportId = c.Guid(nullable: false),
                    CentralReportMemberId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralMonthlyReportMember_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.CentralMonthlyReport",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    ReportNo = c.String(nullable: false, maxLength: 256),
                    MdLocationId = c.Guid(nullable: false),
                    ReportingPeriodMonth = c.Int(nullable: false),
                    ReportingPeriodYear = c.Int(nullable: false),
                    Status = c.String(nullable: false, maxLength: 128),
                    WorkflowInstanceId = c.Guid(nullable: false),
                    MDEnterpriseId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralMonthlyReport_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.CentralMonthlyReportSection",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    CentralMonthlyReportSectionTemplateId = c.Guid(nullable: false),
                    CentralMonthlyReportId = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 256),
                    Description = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralMonthlyReportSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.CentralMonthlyReportSubSection",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    CentralMonthlyReportSubSectionTemplateId = c.Guid(nullable: false),
                    CentralMonthlyReportSectionId = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 256),
                    Description = c.String(),
                    IsManHours = c.Boolean(nullable: false),
                    SequenceNo = c.Int(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralMonthlyReportSubSection_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.CentralMonthlyReportData",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    CentralMonthlyReportDataTemplateId = c.Guid(nullable: false),
                    CentralMonthlyReportSubSectionId = c.Guid(nullable: false),
                    FieldName = c.String(nullable: false, maxLength: 256),
                    DisplayName = c.String(),
                    SequenceNo = c.Int(nullable: false),
                    DataType = c.String(maxLength: 256),
                    OnshoreValue = c.Decimal(precision: 18, scale: 2),
                    OffshoreValue = c.Decimal(precision: 18, scale: 2),
                    CentralMonthlyReportId = c.Guid(nullable: false),
                    HasAvailableTooltip = c.Boolean(),
                    HasDisplaySameRow = c.Boolean(),
                    Tooltip = c.String(),
                    OtherTooltip = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_CentralMonthlyReportData_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateIndex("dbo.RegulatoryNonCompliance", "UpdatedById");
            CreateIndex("dbo.RegulatoryNonCompliance", "InsertedById");
            CreateIndex("dbo.RegulatoryNonCompliance", "IsDeleted");
            CreateIndex("dbo.RegulatoryNonCompliance", "FacilityMonthlyReportId");
            CreateIndex("dbo.RCDMonthlyReportLocation", "UpdatedById");
            CreateIndex("dbo.RCDMonthlyReportLocation", "InsertedById");
            CreateIndex("dbo.RCDMonthlyReportLocation", "IsDeleted");
            CreateIndex("dbo.RCDMonthlyReportLocation", "RCDMonthlyReportId");
            CreateIndex("dbo.RCDMonthlyReportLocation", "FacilityMonthlyReportId");
            CreateIndex("dbo.RCDMonthlyReport", "UpdatedById");
            CreateIndex("dbo.RCDMonthlyReport", "InsertedById");
            CreateIndex("dbo.RCDMonthlyReport", "IsDeleted");
            CreateIndex("dbo.RCDMonthlyReport", "Status");
            CreateIndex("dbo.RCDMonthlyReport", "ReportingPeriodYear");
            CreateIndex("dbo.RCDMonthlyReport", "ReportingPeriodMonth");
            CreateIndex("dbo.RCDMonthlyReport", "LocationId");
            CreateIndex("dbo.RCDMonthlyReport", "CentralReportMemberId");
            CreateIndex("dbo.RCDMonthlyReportSection", "UpdatedById");
            CreateIndex("dbo.RCDMonthlyReportSection", "InsertedById");
            CreateIndex("dbo.RCDMonthlyReportSection", "IsDeleted");
            CreateIndex("dbo.RCDMonthlyReportSection", "RCDMonthlyReportId");
            CreateIndex("dbo.RCDMonthlyReportSubSection", "UpdatedById");
            CreateIndex("dbo.RCDMonthlyReportSubSection", "InsertedById");
            CreateIndex("dbo.RCDMonthlyReportSubSection", "IsDeleted");
            CreateIndex("dbo.RCDMonthlyReportSubSection", "RCDMonthlyReportSectionId");
            CreateIndex("dbo.RCDMonthlyReportData", "UpdatedById");
            CreateIndex("dbo.RCDMonthlyReportData", "InsertedById");
            CreateIndex("dbo.RCDMonthlyReportData", "IsDeleted");
            CreateIndex("dbo.RCDMonthlyReportData", "InternalName");
            CreateIndex("dbo.RCDMonthlyReportData", "RCDMonthlyReportSubSectionId");
            CreateIndex("dbo.FacilityMonthlyReportTemplate", "UpdatedById");
            CreateIndex("dbo.FacilityMonthlyReportTemplate", "InsertedById");
            CreateIndex("dbo.FacilityMonthlyReportTemplate", "IsDeleted");
            CreateIndex("dbo.FacilityMonthlyReportTemplate", "Name");
            CreateIndex("dbo.FacilityMonthlyReportSectionTemplate", "UpdatedById");
            CreateIndex("dbo.FacilityMonthlyReportSectionTemplate", "InsertedById");
            CreateIndex("dbo.FacilityMonthlyReportSectionTemplate", "IsDeleted");
            CreateIndex("dbo.FacilityMonthlyReportSectionTemplate", "FacilityMonthlyReportTemplateId");
            CreateIndex("dbo.FacilityMonthlyReportSubSectionTemplate", "UpdatedById");
            CreateIndex("dbo.FacilityMonthlyReportSubSectionTemplate", "InsertedById");
            CreateIndex("dbo.FacilityMonthlyReportSubSectionTemplate", "IsDeleted");
            CreateIndex("dbo.FacilityMonthlyReportSubSectionTemplate", "FacilityMonthlyReportSectionTemplateId");
            CreateIndex("dbo.FacilityMonthlyReportDataTemplate", "UpdatedById");
            CreateIndex("dbo.FacilityMonthlyReportDataTemplate", "InsertedById");
            CreateIndex("dbo.FacilityMonthlyReportDataTemplate", "IsDeleted");
            CreateIndex("dbo.FacilityMonthlyReportDataTemplate", "InternalName");
            CreateIndex("dbo.FacilityMonthlyReportDataTemplate", "FacilityMonthlyReportSubSectionTemplateId");
            CreateIndex("dbo.FacilityMonthlyReport", "UpdatedById");
            CreateIndex("dbo.FacilityMonthlyReport", "InsertedById");
            CreateIndex("dbo.FacilityMonthlyReport", "IsDeleted");
            CreateIndex("dbo.FacilityMonthlyReport", "Status");
            CreateIndex("dbo.FacilityMonthlyReport", "ReportingPeriodYear");
            CreateIndex("dbo.FacilityMonthlyReport", "ReportingPeriodMonth");
            CreateIndex("dbo.FacilityMonthlyReport", "LocationId");
            CreateIndex("dbo.FacilityMonthlyReport", "FacilityMonthlyReportTemplateId");
            CreateIndex("dbo.FacilityMonthlyReportSection", "UpdatedById");
            CreateIndex("dbo.FacilityMonthlyReportSection", "InsertedById");
            CreateIndex("dbo.FacilityMonthlyReportSection", "IsDeleted");
            CreateIndex("dbo.FacilityMonthlyReportSection", "FacilityMonthlyReportId");
            CreateIndex("dbo.FacilityMonthlyReportSubSection", "UpdatedById");
            CreateIndex("dbo.FacilityMonthlyReportSubSection", "InsertedById");
            CreateIndex("dbo.FacilityMonthlyReportSubSection", "IsDeleted");
            CreateIndex("dbo.FacilityMonthlyReportSubSection", "FacilityMonthlyReportSectionId");
            CreateIndex("dbo.FacilityMonthlyReportData", "UpdatedById");
            CreateIndex("dbo.FacilityMonthlyReportData", "InsertedById");
            CreateIndex("dbo.FacilityMonthlyReportData", "IsDeleted");
            CreateIndex("dbo.FacilityMonthlyReportData", "InternalName");
            CreateIndex("dbo.FacilityMonthlyReportData", "FacilityMonthlyReportSubSectionId");
            CreateIndex("dbo.CentralReportMember", "UpdatedById");
            CreateIndex("dbo.CentralReportMember", "InsertedById");
            CreateIndex("dbo.CentralReportMember", "IsDeleted");
            CreateIndex("dbo.CentralMonthlyReportMember", "UpdatedById");
            CreateIndex("dbo.CentralMonthlyReportMember", "InsertedById");
            CreateIndex("dbo.CentralMonthlyReportMember", "IsDeleted");
            CreateIndex("dbo.CentralMonthlyReportMember", "CentralReportMemberId");
            CreateIndex("dbo.CentralMonthlyReportMember", "CentralMonthlyReportId");
            CreateIndex("dbo.CentralMonthlyReport", "UpdatedById");
            CreateIndex("dbo.CentralMonthlyReport", "InsertedById");
            CreateIndex("dbo.CentralMonthlyReport", "IsDeleted");
            CreateIndex("dbo.CentralMonthlyReport", "Status");
            CreateIndex("dbo.CentralMonthlyReport", "ReportingPeriodYear");
            CreateIndex("dbo.CentralMonthlyReport", "ReportingPeriodMonth");
            CreateIndex("dbo.CentralMonthlyReport", "MdLocationId");
            CreateIndex("dbo.CentralMonthlyReportSection", "UpdatedById");
            CreateIndex("dbo.CentralMonthlyReportSection", "InsertedById");
            CreateIndex("dbo.CentralMonthlyReportSection", "IsDeleted");
            CreateIndex("dbo.CentralMonthlyReportSection", "CentralMonthlyReportId");
            CreateIndex("dbo.CentralMonthlyReportSubSection", "UpdatedById");
            CreateIndex("dbo.CentralMonthlyReportSubSection", "InsertedById");
            CreateIndex("dbo.CentralMonthlyReportSubSection", "IsDeleted");
            CreateIndex("dbo.CentralMonthlyReportSubSection", "CentralMonthlyReportSectionId");
            CreateIndex("dbo.CentralMonthlyReportData", "UpdatedById");
            CreateIndex("dbo.CentralMonthlyReportData", "InsertedById");
            CreateIndex("dbo.CentralMonthlyReportData", "IsDeleted");
            CreateIndex("dbo.CentralMonthlyReportData", "FieldName");
            CreateIndex("dbo.CentralMonthlyReportData", "CentralMonthlyReportSubSectionId");
            AddForeignKey("dbo.RegulatoryNonCompliance", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.RegulatoryNonCompliance", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.RegulatoryNonCompliance", "FacilityMonthlyReportId", "dbo.FacilityMonthlyReport", "Id");
            AddForeignKey("dbo.RCDMonthlyReportData", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.RCDMonthlyReportSubSection", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.RCDMonthlyReportSection", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.RCDMonthlyReportSubSection", "RCDMonthlyReportSectionId", "dbo.RCDMonthlyReportSection", "Id");
            AddForeignKey("dbo.RCDMonthlyReport", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.RCDMonthlyReportSection", "RCDMonthlyReportId", "dbo.RCDMonthlyReport", "Id");
            AddForeignKey("dbo.RCDMonthlyReportLocation", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.RCDMonthlyReportLocation", "RCDMonthlyReportId", "dbo.RCDMonthlyReport", "Id");
            AddForeignKey("dbo.RCDMonthlyReportLocation", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.RCDMonthlyReportLocation", "FacilityMonthlyReportId", "dbo.FacilityMonthlyReport", "Id");
            AddForeignKey("dbo.RCDMonthlyReport", "LocationId", "dbo.MDLocation", "Id");
            AddForeignKey("dbo.RCDMonthlyReport", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.RCDMonthlyReport", "CentralReportMemberId", "dbo.CentralReportMember", "Id");
            AddForeignKey("dbo.RCDMonthlyReportSection", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.RCDMonthlyReportData", "RCDMonthlyReportSubSectionId", "dbo.RCDMonthlyReportSubSection", "Id");
            AddForeignKey("dbo.RCDMonthlyReportSubSection", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.RCDMonthlyReportData", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.FacilityMonthlyReportDataTemplate", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.FacilityMonthlyReportDataTemplate", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.FacilityMonthlyReportSubSectionTemplate", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.FacilityMonthlyReportSubSectionTemplate", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.FacilityMonthlyReportSectionTemplate", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.FacilityMonthlyReportSectionTemplate", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.FacilityMonthlyReportTemplate", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.FacilityMonthlyReportTemplate", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.FacilityMonthlyReportSectionTemplate", "FacilityMonthlyReportTemplateId", "dbo.FacilityMonthlyReportTemplate", "Id");
            AddForeignKey("dbo.FacilityMonthlyReport", "FacilityMonthlyReportTemplateId", "dbo.FacilityMonthlyReportTemplate", "Id");
            AddForeignKey("dbo.FacilityMonthlyReportSubSectionTemplate", "FacilityMonthlyReportSectionTemplateId", "dbo.FacilityMonthlyReportSectionTemplate", "Id");
            AddForeignKey("dbo.FacilityMonthlyReportDataTemplate", "FacilityMonthlyReportSubSectionTemplateId", "dbo.FacilityMonthlyReportSubSectionTemplate", "Id");
            AddForeignKey("dbo.FacilityMonthlyReportData", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.FacilityMonthlyReportData", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.FacilityMonthlyReportSubSection", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.FacilityMonthlyReportSubSection", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.FacilityMonthlyReportSection", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.FacilityMonthlyReportSection", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.FacilityMonthlyReportSubSection", "FacilityMonthlyReportSectionId", "dbo.FacilityMonthlyReportSection", "Id");
            AddForeignKey("dbo.FacilityMonthlyReport", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.FacilityMonthlyReport", "LocationId", "dbo.MDLocation", "Id");
            AddForeignKey("dbo.FacilityMonthlyReport", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.FacilityMonthlyReportSection", "FacilityMonthlyReportId", "dbo.FacilityMonthlyReport", "Id");
            AddForeignKey("dbo.FacilityMonthlyReportData", "FacilityMonthlyReportSubSectionId", "dbo.FacilityMonthlyReportSubSection", "Id");
            AddForeignKey("dbo.CentralMonthlyReportData", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.CentralMonthlyReportData", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.CentralMonthlyReportSubSection", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.CentralMonthlyReportSubSection", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.CentralMonthlyReportSection", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.CentralMonthlyReportSection", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.CentralMonthlyReportSubSection", "CentralMonthlyReportSectionId", "dbo.CentralMonthlyReportSection", "Id");
            AddForeignKey("dbo.CentralMonthlyReport", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.CentralMonthlyReport", "MdLocationId", "dbo.MDLocation", "Id");
            AddForeignKey("dbo.CentralMonthlyReport", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.CentralMonthlyReportSection", "CentralMonthlyReportId", "dbo.CentralMonthlyReport", "Id");
            AddForeignKey("dbo.CentralMonthlyReportMember", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.CentralMonthlyReportMember", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.CentralReportMember", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.CentralReportMember", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.CentralMonthlyReportMember", "CentralReportMemberId", "dbo.CentralReportMember", "Id");
            AddForeignKey("dbo.CentralMonthlyReportMember", "CentralMonthlyReportId", "dbo.CentralMonthlyReport", "Id");
            AddForeignKey("dbo.CentralMonthlyReportData", "CentralMonthlyReportSubSectionId", "dbo.CentralMonthlyReportSubSection", "Id");
        }
    }
}
