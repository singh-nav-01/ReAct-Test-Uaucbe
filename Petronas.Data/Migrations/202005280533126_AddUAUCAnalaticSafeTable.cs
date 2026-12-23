namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddUAUCAnalaticSafeTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UAUCAnalyticSafe",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Act1 = c.String(maxLength: 255),
                    Act2 = c.String(maxLength: 255),
                    Act3 = c.String(maxLength: 255),
                    Act4 = c.String(maxLength: 255),
                    Act5 = c.String(maxLength: 255),
                    Act6 = c.String(maxLength: 255),
                    Act7 = c.String(maxLength: 255),
                    Act8 = c.String(maxLength: 255),
                    Act9 = c.String(maxLength: 255),
                    Act10 = c.String(maxLength: 255),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticSafe_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            AddColumn("dbo.UAUCAnalytic", "Type", c => c.Int());
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCAnalyticSafe", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCAnalyticSafe", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCAnalyticSafe", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCAnalyticSafe", new[] { "InsertedById" });
            DropIndex("dbo.UAUCAnalyticSafe", new[] { "IsDeleted" });
            DropColumn("dbo.UAUCAnalytic", "Type");
            DropTable("dbo.UAUCAnalyticSafe",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticSafe_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
