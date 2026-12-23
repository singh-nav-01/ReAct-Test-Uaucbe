namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddScheduletable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Schedule",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Status = c.String(maxLength: 10),
                    RunningTime = c.DateTime(nullable: false),
                    Url = c.String(),
                    Type = c.String(maxLength: 10),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Schedule_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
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
            DropForeignKey("dbo.Schedule", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.Schedule", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.Schedule", new[] { "UpdatedById" });
            DropIndex("dbo.Schedule", new[] { "InsertedById" });
            DropIndex("dbo.Schedule", new[] { "IsDeleted" });
            DropTable("dbo.Schedule",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Schedule_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
