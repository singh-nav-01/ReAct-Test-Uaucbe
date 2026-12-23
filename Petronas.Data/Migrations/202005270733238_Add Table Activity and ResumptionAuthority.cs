namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddTableActivityandResumptionAuthority : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UAUCReportActivity",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    UAUCReportId = c.Guid(nullable: false),
                    ActivityId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCReportActivity_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.UAUCReport", t => t.UAUCReportId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.UAUCReportId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.UAUCReportOtherResumptionAuthority",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    UAUCReportId = c.Guid(nullable: false),
                    UserName = c.String(),
                    UserId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCReportOtherResumptionAuthority_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.UAUCReport", t => t.UAUCReportId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.UAUCReportId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            AddColumn("dbo.UAUCReport", "Remark", c => c.String(maxLength: 256));
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCReportOtherResumptionAuthority", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCReportOtherResumptionAuthority", "UAUCReportId", "dbo.UAUCReport");
            DropForeignKey("dbo.UAUCReportOtherResumptionAuthority", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCReportActivity", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCReportActivity", "UAUCReportId", "dbo.UAUCReport");
            DropForeignKey("dbo.UAUCReportActivity", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCReportOtherResumptionAuthority", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCReportOtherResumptionAuthority", new[] { "InsertedById" });
            DropIndex("dbo.UAUCReportOtherResumptionAuthority", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCReportOtherResumptionAuthority", new[] { "UAUCReportId" });
            DropIndex("dbo.UAUCReportActivity", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCReportActivity", new[] { "InsertedById" });
            DropIndex("dbo.UAUCReportActivity", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCReportActivity", new[] { "UAUCReportId" });
            DropColumn("dbo.UAUCReport", "Remark");
            DropTable("dbo.UAUCReportOtherResumptionAuthority",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCReportOtherResumptionAuthority_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.UAUCReportActivity",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCReportActivity_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
