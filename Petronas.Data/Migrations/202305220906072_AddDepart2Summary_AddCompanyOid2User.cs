namespace Petronas.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDepart2Summary_AddCompanyOid2User : DbMigrationBase
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "CompanyOid", c => c.String(maxLength: 4));
            AddColumn("dbo.AspNetUsers", "OrgaCompanyName", c => c.String(maxLength: 255));
            AddColumn("summary.HazardCategory", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.HazardCategoryExtension", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.HazardExtension", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.HazardPotentialIncidentExtension", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.HazardPotentialIncident", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.HazardPotentialIncidentSubcategory", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.Hazard", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.NearRepeatDetails", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.NearRepeatParentChecklistDetails", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.NearRepeat", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.PotentialIncidentCategory", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.ZetoCategory", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.ZetoPotentialIncident", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.Zeto", "SponsoringDepartmentId", c => c.Guid());
            CreateIndex("summary.HazardCategory", "SponsoringDepartmentId");
            CreateIndex("summary.HazardCategoryExtension", "SponsoringDepartmentId");
            CreateIndex("summary.HazardExtension", "SponsoringDepartmentId");
            CreateIndex("summary.HazardPotentialIncidentExtension", "SponsoringDepartmentId");
            CreateIndex("summary.HazardPotentialIncident", "SponsoringDepartmentId");
            CreateIndex("summary.HazardPotentialIncidentSubcategory", "SponsoringDepartmentId");
            CreateIndex("summary.Hazard", "SponsoringDepartmentId");
            CreateIndex("summary.NearRepeatDetails", "SponsoringDepartmentId");
            CreateIndex("summary.NearRepeatParentChecklistDetails", "SponsoringDepartmentId");
            CreateIndex("summary.NearRepeat", "SponsoringDepartmentId");
            CreateIndex("summary.PotentialIncidentCategory", "SponsoringDepartmentId");
            CreateIndex("summary.ZetoCategory", "SponsoringDepartmentId");
            CreateIndex("summary.ZetoPotentialIncident", "SponsoringDepartmentId");
            CreateIndex("summary.Zeto", "SponsoringDepartmentId");
            AddForeignKey("summary.HazardCategory", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.HazardCategoryExtension", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.HazardExtension", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.HazardPotentialIncidentExtension", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.HazardPotentialIncident", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.HazardPotentialIncidentSubcategory", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.Hazard", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.NearRepeatDetails", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.NearRepeatParentChecklistDetails", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.NearRepeat", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.PotentialIncidentCategory", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.ZetoCategory", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.ZetoPotentialIncident", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.Zeto", "SponsoringDepartmentId", "dbo.MDLocation", "Id");

            // Exec SQL change store
            ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_HAZARD.sql");
            ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_HAZARD_CATEGORY.sql");
            ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_HAZARD_POTENTIALINCIDENT.sql");
            ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_HAZARD_POTENTIALINCIDENT_SUBCATEGORY.sql");

            ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_NEARREPEAT.sql");
            ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_NEARREPEAT_DETAILS.sql");
            ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_NEARREPEAT_PARENTCHECKLIST_DETAILS.sql");

            ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_POTENTIAL_INCIDENT_CATEGORY.sql");

            ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_ZETO.sql");
            ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_ZETO_CATEGORY.sql");
            ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_ZETO_POTENTIALINCIDENT.sql");

            ExecuteSqlFiles(@"Migrations\Scripts\20220725_SP_SYNC_DATA_HAZARD_CATEGORY_EXTENSION.sql");
            ExecuteSqlFiles(@"Migrations\Scripts\20220725_SP_SYNC_DATA_HAZARD_EXTENSION.sql");
            ExecuteSqlFiles(@"Migrations\Scripts\20220725_SP_SYNC_DATA_HAZARD_POTENTIALINCIDENT_EXTENSION.sql");
        }
        
        public override void Down()
        {
            DropForeignKey("summary.Zeto", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.ZetoPotentialIncident", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.ZetoCategory", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.PotentialIncidentCategory", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.NearRepeat", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.NearRepeatParentChecklistDetails", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.NearRepeatDetails", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.Hazard", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardPotentialIncidentSubcategory", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardPotentialIncident", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardPotentialIncidentExtension", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardExtension", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardCategoryExtension", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardCategory", "SponsoringDepartmentId", "dbo.MDLocation");
            DropIndex("summary.Zeto", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.ZetoPotentialIncident", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.ZetoCategory", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.PotentialIncidentCategory", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.NearRepeat", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.NearRepeatParentChecklistDetails", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.NearRepeatDetails", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.Hazard", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.HazardPotentialIncidentSubcategory", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.HazardPotentialIncident", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.HazardPotentialIncidentExtension", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.HazardExtension", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.HazardCategoryExtension", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.HazardCategory", new[] { "SponsoringDepartmentId" });
            DropColumn("summary.Zeto", "SponsoringDepartmentId");
            DropColumn("summary.ZetoPotentialIncident", "SponsoringDepartmentId");
            DropColumn("summary.ZetoCategory", "SponsoringDepartmentId");
            DropColumn("summary.PotentialIncidentCategory", "SponsoringDepartmentId");
            DropColumn("summary.NearRepeat", "SponsoringDepartmentId");
            DropColumn("summary.NearRepeatParentChecklistDetails", "SponsoringDepartmentId");
            DropColumn("summary.NearRepeatDetails", "SponsoringDepartmentId");
            DropColumn("summary.Hazard", "SponsoringDepartmentId");
            DropColumn("summary.HazardPotentialIncidentSubcategory", "SponsoringDepartmentId");
            DropColumn("summary.HazardPotentialIncident", "SponsoringDepartmentId");
            DropColumn("summary.HazardPotentialIncidentExtension", "SponsoringDepartmentId");
            DropColumn("summary.HazardExtension", "SponsoringDepartmentId");
            DropColumn("summary.HazardCategoryExtension", "SponsoringDepartmentId");
            DropColumn("summary.HazardCategory", "SponsoringDepartmentId");
            DropColumn("dbo.AspNetUsers", "OrgaCompanyName");
            DropColumn("dbo.AspNetUsers", "CompanyOid");
        }
    }
}
