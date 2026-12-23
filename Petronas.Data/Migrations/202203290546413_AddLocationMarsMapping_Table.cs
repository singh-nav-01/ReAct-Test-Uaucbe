namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddLocationMarsMapping_Table : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MDLocationMarsMapping",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    LocationId = c.Guid(nullable: false),
                    MappingIds = c.String(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDLocationMarsMapping_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            DropColumn("dbo.MDLocation", "MarsLocationId");
        }

        public override void Down()
        {
            AddColumn("dbo.MDLocation", "MarsLocationId", c => c.Guid());
            DropForeignKey("dbo.MDLocationMarsMapping", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDLocationMarsMapping", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.MDLocationMarsMapping", new[] { "UpdatedById" });
            DropIndex("dbo.MDLocationMarsMapping", new[] { "InsertedById" });
            DropIndex("dbo.MDLocationMarsMapping", new[] { "IsDeleted" });
            DropTable("dbo.MDLocationMarsMapping",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDLocationMarsMapping_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
