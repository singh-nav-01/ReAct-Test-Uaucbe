namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class adduaucnearrepeattable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UAUCAnalyticNearRepeat",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Rid = c.Long(),
                    Description = c.String(),
                    Duplication = c.Boolean(),
                    Location = c.String(),
                    LocationId = c.Guid(),
                    Checklist = c.String(),
                    ChecklistId = c.Guid(),
                    EntityStack = c.String(),
                    ActivityStack = c.String(),
                    LocationStack = c.String(),
                    PeopleStack = c.String(),
                    IssueStack = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticNearRepeat_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCAnalyticNearRepeat", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCAnalyticNearRepeat", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCAnalyticNearRepeat", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCAnalyticNearRepeat", new[] { "InsertedById" });
            DropIndex("dbo.UAUCAnalyticNearRepeat", new[] { "IsDeleted" });
            DropTable("dbo.UAUCAnalyticNearRepeat",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticNearRepeat_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
