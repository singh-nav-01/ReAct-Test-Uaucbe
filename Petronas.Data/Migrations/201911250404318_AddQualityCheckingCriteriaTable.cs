namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddQualityCheckingCriteriaTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.QualityCheckingCriterria",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    IsLocation = c.Boolean(nullable: false),
                    IsPeople = c.Boolean(nullable: false),
                    IsActivity = c.Boolean(nullable: false),
                    IsEntity = c.Boolean(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_QualityCheckingCriteria_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.MDEnterprise", t => t.Id)
                .Index(t => t.Id)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

        }

        public override void Down()
        {
            DropForeignKey("dbo.QualityCheckingCriterria", "Id", "dbo.MDEnterprise");
            DropForeignKey("dbo.QualityCheckingCriterria", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.QualityCheckingCriterria", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.QualityCheckingCriterria", new[] { "UpdatedById" });
            DropIndex("dbo.QualityCheckingCriterria", new[] { "InsertedById" });
            DropIndex("dbo.QualityCheckingCriterria", new[] { "IsDeleted" });
            DropIndex("dbo.QualityCheckingCriterria", new[] { "Id" });
            DropTable("dbo.QualityCheckingCriterria",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_QualityCheckingCriteria_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
