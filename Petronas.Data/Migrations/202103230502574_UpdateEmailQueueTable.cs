namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class UpdateEmailQueueTable : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.EventGridLog", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.EventGridLog", "UpdatedById", "dbo.AspNetUsers");
            DropIndex("dbo.EventGridLog", new[] { "IsDeleted" });
            DropIndex("dbo.EventGridLog", new[] { "InsertedById" });
            DropIndex("dbo.EventGridLog", new[] { "UpdatedById" });
            AddColumn("dbo.EmailQueue", "SentAt", c => c.DateTime());
            AddColumn("dbo.EmailQueue", "NextRetryAt", c => c.DateTime());
            DropColumn("dbo.EmailQueue", "SendDateTime");
            DropTable("dbo.EventGridLog",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_EventGridLog_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }

        public override void Down()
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
                .PrimaryKey(t => t.Id);

            AddColumn("dbo.EmailQueue", "SendDateTime", c => c.DateTime());
            DropColumn("dbo.EmailQueue", "NextRetryAt");
            DropColumn("dbo.EmailQueue", "SentAt");
            CreateIndex("dbo.EventGridLog", "UpdatedById");
            CreateIndex("dbo.EventGridLog", "InsertedById");
            CreateIndex("dbo.EventGridLog", "IsDeleted");
            AddForeignKey("dbo.EventGridLog", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.EventGridLog", "InsertedById", "dbo.AspNetUsers", "Id");
        }
    }
}
