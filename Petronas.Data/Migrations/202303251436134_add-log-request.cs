namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class addlogrequest : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.LogRequests",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Data = c.String(),
                    Url = c.String(),
                    Requester = c.String(),
                    ErrorMessage = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_LogRequest_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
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
            DropForeignKey("dbo.LogRequests", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.LogRequests", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.LogRequests", new[] { "UpdatedById" });
            DropIndex("dbo.LogRequests", new[] { "InsertedById" });
            DropIndex("dbo.LogRequests", new[] { "IsDeleted" });
            DropTable("dbo.LogRequests",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_LogRequest_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
