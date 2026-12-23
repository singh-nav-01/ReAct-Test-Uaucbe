namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddUAUCAnaticTS : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UAUCAnalyticTS",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    ParentChecklistId = c.Guid(nullable: false),
                    Date = c.DateTime(nullable: false),
                    ColorCode = c.String(maxLength: 16),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticTS_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.MDChecklist", t => t.ParentChecklistId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.ParentChecklistId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCAnalyticTS", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCAnalyticTS", "ParentChecklistId", "dbo.MDChecklist");
            DropForeignKey("dbo.UAUCAnalyticTS", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCAnalyticTS", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCAnalyticTS", new[] { "InsertedById" });
            DropIndex("dbo.UAUCAnalyticTS", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCAnalyticTS", new[] { "ParentChecklistId" });
            DropTable("dbo.UAUCAnalyticTS",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticTS_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
