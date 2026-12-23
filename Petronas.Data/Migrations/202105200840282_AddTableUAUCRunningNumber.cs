namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddTableUAUCRunningNumber : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UAUCRunningNumber",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    RunningNumber = c.Int(nullable: false),
                    ObservationYear = c.Int(nullable: false),
                    MDEnterpriseId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCRunningNumber_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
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
            DropForeignKey("dbo.UAUCRunningNumber", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCRunningNumber", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCRunningNumber", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCRunningNumber", new[] { "InsertedById" });
            DropIndex("dbo.UAUCRunningNumber", new[] { "IsDeleted" });
            DropTable("dbo.UAUCRunningNumber",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCRunningNumber_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
