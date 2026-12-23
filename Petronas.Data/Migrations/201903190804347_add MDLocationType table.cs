namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class addMDLocationTypetable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MDLocationType",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDLocationType_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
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
            DropForeignKey("dbo.MDLocationType", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDLocationType", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.MDLocationType", new[] { "UpdatedById" });
            DropIndex("dbo.MDLocationType", new[] { "InsertedById" });
            DropIndex("dbo.MDLocationType", new[] { "IsDeleted" });
            DropTable("dbo.MDLocationType",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDLocationType_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
