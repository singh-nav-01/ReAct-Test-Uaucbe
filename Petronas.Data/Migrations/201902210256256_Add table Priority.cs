namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddtablePriority : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Priority",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 255),
                    Description = c.String(),
                    Status = c.String(nullable: false, maxLength: 50),
                    iHSE = c.String(maxLength: 255),
                    iHSEValue = c.String(maxLength: 255),
                    iHSEName = c.String(),
                    Duration = c.Int(nullable: false),
                    DurationCategory = c.String(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Priority_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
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
            DropForeignKey("dbo.Priority", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.Priority", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.Priority", new[] { "UpdatedById" });
            DropIndex("dbo.Priority", new[] { "InsertedById" });
            DropIndex("dbo.Priority", new[] { "IsDeleted" });
            DropTable("dbo.Priority",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Priority_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
