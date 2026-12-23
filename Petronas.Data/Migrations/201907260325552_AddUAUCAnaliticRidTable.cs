namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddUAUCAnaliticRidTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UAUCAnalyticRid",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    ReportId = c.Guid(nullable: false),
                    Rid = c.Byte(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticRid_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.UAUCReport", t => t.ReportId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.ReportId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCAnalyticRid", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCAnalyticRid", "ReportId", "dbo.UAUCReport");
            DropForeignKey("dbo.UAUCAnalyticRid", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCAnalyticRid", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCAnalyticRid", new[] { "InsertedById" });
            DropIndex("dbo.UAUCAnalyticRid", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCAnalyticRid", new[] { "ReportId" });
            DropTable("dbo.UAUCAnalyticRid",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticRid_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
