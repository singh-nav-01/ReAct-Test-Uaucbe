namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class MergeDBReview2 : DbMigration
    {
        public override void Up()
        {
            //CreateTable(
            //    "dbo.UAUCAnalytic",
            //    c => new
            //        {
            //            Id = c.Guid(nullable: false),
            //            IllnessInjury = c.Boolean(),
            //            FireExplosion = c.Boolean(),
            //            Lopc = c.Boolean(),
            //            PotentialZetoId = c.Guid(),
            //            Rid = c.Byte(),
            //            DescTranslated = c.String(),
            //            WordCount = c.Byte(),
            //            ElementCount = c.Byte(),
            //            PoorQuality = c.Boolean(),
            //            LocationModified = c.String(),
            //            SiteModified = c.String(),
            //            LocLvl3 = c.String(),
            //            LocLvl4 = c.String(),
            //            OpuName = c.String(),
            //            BussUnit = c.String(),
            //            IsDeleted = c.Boolean(nullable: false),
            //            InsertedById = c.Guid(nullable: false),
            //            InsertedAt = c.DateTime(nullable: false),
            //            UpdatedById = c.Guid(nullable: false),
            //            UpdatedAt = c.DateTime(nullable: false),
            //        },
            //    annotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_UAUCAnalytic_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    })
            //    .PrimaryKey(t => t.Id)
            //    .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
            //    .ForeignKey("dbo.UAUCAnalyticZeto", t => t.PotentialZetoId)
            //    .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
            //    .ForeignKey("dbo.UAUCReport", t => t.Id)
            //    .Index(t => t.Id)
            //    .Index(t => t.PotentialZetoId)
            //    .Index(t => t.IsDeleted)
            //    .Index(t => t.InsertedById)
            //    .Index(t => t.UpdatedById);

            //CreateTable(
            //    "dbo.UAUCAnalyticZeto",
            //    c => new
            //        {
            //            Id = c.Guid(nullable: false),
            //            ZetoDescription = c.String(),
            //            IsDeleted = c.Boolean(nullable: false),
            //            InsertedById = c.Guid(nullable: false),
            //            InsertedAt = c.DateTime(nullable: false),
            //            UpdatedById = c.Guid(nullable: false),
            //            UpdatedAt = c.DateTime(nullable: false),
            //        },
            //    annotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_UAUCAnalyticZeto_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    })
            //    .PrimaryKey(t => t.Id)
            //    .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
            //    .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
            //    .Index(t => t.IsDeleted)
            //    .Index(t => t.InsertedById)
            //    .Index(t => t.UpdatedById);

            //CreateTable(
            //    "dbo.UAUCAnalyticPreprocessing",
            //    c => new
            //        {
            //            Id = c.Guid(nullable: false),
            //            UAUCReportId = c.Guid(nullable: false),
            //            People = c.String(),
            //            Entity = c.String(),
            //            Issue = c.String(),
            //            SpecLocation = c.String(),
            //            Activity = c.String(),
            //            IsDeleted = c.Boolean(nullable: false),
            //            InsertedById = c.Guid(nullable: false),
            //            InsertedAt = c.DateTime(nullable: false),
            //            UpdatedById = c.Guid(nullable: false),
            //            UpdatedAt = c.DateTime(nullable: false),
            //        },
            //    annotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_UAUCAnalyticPreprocessing_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    })
            //    .PrimaryKey(t => t.Id)
            //    .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
            //    .ForeignKey("dbo.UAUCReport", t => t.UAUCReportId)
            //    .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
            //    .Index(t => t.UAUCReportId)
            //    .Index(t => t.IsDeleted)
            //    .Index(t => t.InsertedById)
            //    .Index(t => t.UpdatedById);

            //CreateTable(
            //    "dbo.UAUCIncident",
            //    c => new
            //        {
            //            Id = c.Guid(nullable: false),
            //            IncidentNo = c.String(nullable: false, maxLength: 255),
            //            IncidentTitle = c.String(),
            //            IncidentDescription = c.String(),
            //            IncidentType = c.String(),
            //            IncidentDateTime = c.DateTime(),
            //            LocationName = c.String(),
            //            OpuName = c.String(),
            //            Status = c.String(),
            //            IsDeleted = c.Boolean(nullable: false),
            //            InsertedById = c.Guid(nullable: false),
            //            InsertedAt = c.DateTime(nullable: false),
            //            UpdatedById = c.Guid(nullable: false),
            //            UpdatedAt = c.DateTime(nullable: false),
            //        },
            //    annotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_UAUCIncident_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    })
            //    .PrimaryKey(t => t.Id)
            //    .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
            //    .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
            //    .Index(t => t.IsDeleted)
            //    .Index(t => t.InsertedById)
            //    .Index(t => t.UpdatedById);

            //CreateIndex("dbo.UAUCReport", "MDEnterpriseId");
            //CreateIndex("dbo.UAUCReportChecklist", "ChecklistId");
            //AddForeignKey("dbo.UAUCReport", "MDEnterpriseId", "dbo.MDEnterprise", "Id");
            //AddForeignKey("dbo.UAUCReportChecklist", "ChecklistId", "dbo.MDChecklist", "Id");
        }

        public override void Down()
        {
            //DropForeignKey("dbo.UAUCIncident", "UpdatedById", "dbo.AspNetUsers");
            //DropForeignKey("dbo.UAUCIncident", "InsertedById", "dbo.AspNetUsers");
            //DropForeignKey("dbo.UAUCAnalyticPreprocessing", "UpdatedById", "dbo.AspNetUsers");
            //DropForeignKey("dbo.UAUCAnalyticPreprocessing", "UAUCReportId", "dbo.UAUCReport");
            //DropForeignKey("dbo.UAUCAnalyticPreprocessing", "InsertedById", "dbo.AspNetUsers");
            //DropForeignKey("dbo.UAUCReportChecklist", "ChecklistId", "dbo.MDChecklist");
            //DropForeignKey("dbo.UAUCReport", "MDEnterpriseId", "dbo.MDEnterprise");
            //DropForeignKey("dbo.UAUCAnalytic", "Id", "dbo.UAUCReport");
            //DropForeignKey("dbo.UAUCAnalytic", "UpdatedById", "dbo.AspNetUsers");
            //DropForeignKey("dbo.UAUCAnalytic", "PotentialZetoId", "dbo.UAUCAnalyticZeto");
            //DropForeignKey("dbo.UAUCAnalyticZeto", "UpdatedById", "dbo.AspNetUsers");
            //DropForeignKey("dbo.UAUCAnalyticZeto", "InsertedById", "dbo.AspNetUsers");
            //DropForeignKey("dbo.UAUCAnalytic", "InsertedById", "dbo.AspNetUsers");
            //DropIndex("dbo.UAUCIncident", new[] { "UpdatedById" });
            //DropIndex("dbo.UAUCIncident", new[] { "InsertedById" });
            //DropIndex("dbo.UAUCIncident", new[] { "IsDeleted" });
            //DropIndex("dbo.UAUCAnalyticPreprocessing", new[] { "UpdatedById" });
            //DropIndex("dbo.UAUCAnalyticPreprocessing", new[] { "InsertedById" });
            //DropIndex("dbo.UAUCAnalyticPreprocessing", new[] { "IsDeleted" });
            //DropIndex("dbo.UAUCAnalyticPreprocessing", new[] { "UAUCReportId" });
            //DropIndex("dbo.UAUCReportChecklist", new[] { "ChecklistId" });
            //DropIndex("dbo.UAUCAnalyticZeto", new[] { "UpdatedById" });
            //DropIndex("dbo.UAUCAnalyticZeto", new[] { "InsertedById" });
            //DropIndex("dbo.UAUCAnalyticZeto", new[] { "IsDeleted" });
            //DropIndex("dbo.UAUCAnalytic", new[] { "UpdatedById" });
            //DropIndex("dbo.UAUCAnalytic", new[] { "InsertedById" });
            //DropIndex("dbo.UAUCAnalytic", new[] { "IsDeleted" });
            //DropIndex("dbo.UAUCAnalytic", new[] { "PotentialZetoId" });
            //DropIndex("dbo.UAUCAnalytic", new[] { "Id" });
            //DropIndex("dbo.UAUCReport", new[] { "MDEnterpriseId" });
            //DropTable("dbo.UAUCIncident",
            //    removedAnnotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_UAUCIncident_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    });
            //DropTable("dbo.UAUCAnalyticPreprocessing",
            //    removedAnnotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_UAUCAnalyticPreprocessing_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    });
            //DropTable("dbo.UAUCAnalyticZeto",
            //    removedAnnotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_UAUCAnalyticZeto_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    });
            //DropTable("dbo.UAUCAnalytic",
            //    removedAnnotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_UAUCAnalytic_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    });
        }
    }
}
