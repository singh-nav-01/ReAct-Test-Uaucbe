namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddEventGridLogTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.EventGridLog",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Subject = c.String(),
                    EventType = c.String(),
                    Data = c.String(),
                    ReferenceId = c.Guid(),
                    Log = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_EventGridLog_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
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
            DropForeignKey("dbo.EventGridLog", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.EventGridLog", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.EventGridLog", new[] { "UpdatedById" });
            DropIndex("dbo.EventGridLog", new[] { "InsertedById" });
            DropIndex("dbo.EventGridLog", new[] { "IsDeleted" });
            DropTable("dbo.EventGridLog",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_EventGridLog_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
