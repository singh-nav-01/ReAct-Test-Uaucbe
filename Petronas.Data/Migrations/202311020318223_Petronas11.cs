namespace Petronas.Data.Migrations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Infrastructure.Annotations;
    using System.Data.Entity.Migrations;
    
    public partial class Petronas11 : DbMigration
    {
        public override void Up()
        {
          
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.SampleCrud",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        TextBox = c.String(),
                        TextArea = c.String(),
                        DropdownList = c.String(),
                        CheckBox = c.Boolean(nullable: false),
                        RadioButton = c.Boolean(nullable: false),
                        RefNo = c.String(),
                        RichText = c.String(),
                        DateTimePicker = c.DateTime(),
                        PeoplePicker = c.Guid(),
                        SubmittedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        InsertedById = c.Guid(nullable: false),
                        InsertedAt = c.DateTime(nullable: false),
                        UpdatedById = c.Guid(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_SampleCrud_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Attachments",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        FileName = c.String(),
                        Extension = c.String(),
                        Mime = c.String(),
                        ContentFile = c.Binary(),
                        DocumentName = c.String(),
                        Meta = c.String(),
                        AttachmentType = c.String(),
                        DocumentType = c.String(),
                        DocumentUrl = c.String(),
                        ReferenceId = c.Guid(),
                        IsDeleTable = c.Boolean(nullable: false),
                        ReferenceType = c.String(),
                        IsDeleted = c.Boolean(nullable: false),
                        InsertedById = c.Guid(nullable: false),
                        InsertedAt = c.DateTime(nullable: false),
                        UpdatedById = c.Guid(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Attachment_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.MDLocation", "MDEnterprise_Id", c => c.Guid());
            DropForeignKey("dbo.AspNetUsers", "DepartmentId", "dbo.MDLocation");
            DropIndex("dbo.AspNetUsers", new[] { "DepartmentId" });
            DropColumn("summary.Zeto", "CompanyOid");
            DropColumn("summary.ZetoPotentialIncident", "CompanyOid");
            DropColumn("summary.ZetoCategory", "CompanyOid");
            DropColumn("summary.PotentialIncidentCategory", "CompanyOid");
            DropColumn("summary.NearRepeat", "CompanyOid");
            DropColumn("summary.NearRepeatParentChecklistDetails", "CompanyOid");
            DropColumn("summary.NearRepeatDetails", "CompanyOid");
            DropColumn("summary.Hazard", "CompanyOid");
            DropColumn("summary.HazardPotentialIncidentSubcategory", "CompanyOid");
            DropColumn("summary.HazardPotentialIncident", "CompanyOid");
            DropColumn("summary.HazardPotentialIncidentExtension", "CompanyOid");
            DropColumn("summary.HazardExtension", "CompanyOid");
            DropColumn("summary.HazardCategoryExtension", "CompanyOid");
            DropColumn("summary.HazardCategory", "CompanyOid");
            DropColumn("dbo.UAUCReport", "OracleCompanyName");
            DropColumn("dbo.UAUCReport", "CompanyOid");
            DropColumn("dbo.AspNetUsers", "OracleCompanyName");
            DropColumn("dbo.AspNetUsers", "CompanyOid");
            DropTable("oracle.OrganizationUnit");
            DropTable("oracle.EmployeeBasic");
            DropTable("oracle.Company");
            CreateIndex("dbo.SampleCrud", "UpdatedById");
            CreateIndex("dbo.SampleCrud", "InsertedById");
            CreateIndex("dbo.SampleCrud", "IsDeleted");
            CreateIndex("dbo.Attachments", "IsDeleted");
            CreateIndex("dbo.MDLocation", "MDEnterprise_Id");
            AddForeignKey("dbo.SampleCrud", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.SampleCrud", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.MDLocation", "MDEnterprise_Id", "dbo.MDEnterprise", "Id");
        }
    }
}
