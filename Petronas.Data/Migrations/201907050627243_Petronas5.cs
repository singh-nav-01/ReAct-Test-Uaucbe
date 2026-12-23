namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class Petronas5 : DbMigration
    {
        public override void Up()
        {

        }

        public override void Down()
        {
            AddColumn("dbo.UserTemplateUploadHistories", "Error", c => c.String());
            DropForeignKey("dbo.UAUCIncident", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCIncident", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("dbo.UAUCIncident", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCAnalyticPreprocessing", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCAnalyticPreprocessing", "UAUCReportId", "dbo.UAUCReport");
            DropForeignKey("dbo.UAUCAnalyticPreprocessing", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCReportChecklist", "ChecklistId", "dbo.MDChecklist");
            DropForeignKey("dbo.UAUCReport", "MDEnterpriseId", "dbo.MDEnterprise");
            DropForeignKey("dbo.UAUCAnalytic", "Id", "dbo.UAUCReport");
            DropForeignKey("dbo.UAUCAnalytic", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCAnalytic", "PotentialZetoId", "dbo.UAUCAnalyticZeto");
            DropForeignKey("dbo.UAUCAnalyticZeto", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCAnalyticZeto", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCAnalytic", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCIncident", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCIncident", new[] { "InsertedById" });
            DropIndex("dbo.UAUCIncident", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCIncident", new[] { "OpuId" });
            DropIndex("dbo.UAUCAnalyticPreprocessing", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCAnalyticPreprocessing", new[] { "InsertedById" });
            DropIndex("dbo.UAUCAnalyticPreprocessing", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCAnalyticPreprocessing", new[] { "UAUCReportId" });
            DropIndex("dbo.UAUCReportChecklist", new[] { "ChecklistId" });
            DropIndex("dbo.UAUCAnalyticZeto", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCAnalyticZeto", new[] { "InsertedById" });
            DropIndex("dbo.UAUCAnalyticZeto", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCAnalytic", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCAnalytic", new[] { "InsertedById" });
            DropIndex("dbo.UAUCAnalytic", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCAnalytic", new[] { "PotentialZetoId" });
            DropIndex("dbo.UAUCAnalytic", new[] { "Id" });
            DropIndex("dbo.UAUCReport", new[] { "MDEnterpriseId" });
            DropTable("dbo.UAUCIncident",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCIncident_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.UAUCAnalyticPreprocessing",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticPreprocessing_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.UAUCAnalyticZeto",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticZeto_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.UAUCAnalytic",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalytic_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
