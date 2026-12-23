namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class Add_Table_MDCompulsorySetting : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MDCompulsorySetting",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Type = c.String(),
                    IsCompulsory = c.Boolean(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDCompulsorySetting_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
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
            DropForeignKey("dbo.MDCompulsorySetting", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDCompulsorySetting", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.MDCompulsorySetting", new[] { "UpdatedById" });
            DropIndex("dbo.MDCompulsorySetting", new[] { "InsertedById" });
            DropIndex("dbo.MDCompulsorySetting", new[] { "IsDeleted" });
            DropTable("dbo.MDCompulsorySetting",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDCompulsorySetting_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
