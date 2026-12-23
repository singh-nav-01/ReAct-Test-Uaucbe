namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class Add_UAUCAnalyticSubcategory_PISubCategoryTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UAUCAnalyticSubcategory",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    LopcCategory = c.String(),
                    FireCategory = c.String(),
                    FireCauses = c.String(),
                    LopcSubcategories = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticSubcategory_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.UAUCReport", t => t.Id)
                .Index(t => t.Id)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.PotentialSubCategory",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    ColorCode = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_PotentialSubCategory_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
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
            DropForeignKey("dbo.PotentialSubCategory", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.PotentialSubCategory", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCAnalyticSubcategory", "Id", "dbo.UAUCReport");
            DropForeignKey("dbo.UAUCAnalyticSubcategory", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCAnalyticSubcategory", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.PotentialSubCategory", new[] { "UpdatedById" });
            DropIndex("dbo.PotentialSubCategory", new[] { "InsertedById" });
            DropIndex("dbo.PotentialSubCategory", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCAnalyticSubcategory", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCAnalyticSubcategory", new[] { "InsertedById" });
            DropIndex("dbo.UAUCAnalyticSubcategory", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCAnalyticSubcategory", new[] { "Id" });
            DropTable("dbo.PotentialSubCategory",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_PotentialSubCategory_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.UAUCAnalyticSubcategory",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticSubcategory_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
