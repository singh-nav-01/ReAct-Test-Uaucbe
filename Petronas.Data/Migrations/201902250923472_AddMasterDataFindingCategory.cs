namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddMasterDataFindingCategory : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MDFindingCategory",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 100),
                    Description = c.String(),
                    IsActive = c.Boolean(nullable: false),
                    RequireLeastOneActionItem = c.Boolean(nullable: false),
                    ForOtherModules = c.Boolean(nullable: false),
                    Sequence = c.Int(nullable: false),
                    ForUAUC = c.Boolean(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDFindingCategory_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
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
            DropForeignKey("dbo.MDFindingCategory", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDFindingCategory", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.MDFindingCategory", new[] { "UpdatedById" });
            DropIndex("dbo.MDFindingCategory", new[] { "InsertedById" });
            DropIndex("dbo.MDFindingCategory", new[] { "IsDeleted" });
            DropTable("dbo.MDFindingCategory",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDFindingCategory_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
