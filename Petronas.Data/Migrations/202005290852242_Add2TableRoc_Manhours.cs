namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class Add2TableRoc_Manhours : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UAUCAnalyticManhours",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Month = c.Int(nullable: false),
                    LocationId = c.Guid(),
                    UaucCount = c.Int(nullable: false),
                    Manhours = c.Int(nullable: false),
                    ManhoursPerDay = c.Int(nullable: false),
                    Numberofworkers = c.Int(nullable: false),
                    UaucStaffRatiobyMonth = c.Int(nullable: false),
                    RemainingUauc = c.Int(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticManhour_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.MDLocation", t => t.LocationId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.LocationId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.UAUCAnalyticROC",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    MDEnterpriseId = c.Guid(),
                    LocationId = c.Guid(),
                    UcCount = c.Int(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticROC_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.MDEnterprise", t => t.MDEnterpriseId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.MDLocation", t => t.LocationId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.MDEnterpriseId)
                .Index(t => t.LocationId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCAnalyticROC", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCAnalyticROC", "LocationId", "dbo.MDLocation");
            DropForeignKey("dbo.UAUCAnalyticROC", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCAnalyticROC", "MDEnterpriseId", "dbo.MDEnterprise");
            DropForeignKey("dbo.UAUCAnalyticManhours", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCAnalyticManhours", "LocationId", "dbo.MDLocation");
            DropForeignKey("dbo.UAUCAnalyticManhours", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCAnalyticROC", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCAnalyticROC", new[] { "InsertedById" });
            DropIndex("dbo.UAUCAnalyticROC", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCAnalyticROC", new[] { "LocationId" });
            DropIndex("dbo.UAUCAnalyticROC", new[] { "MDEnterpriseId" });
            DropIndex("dbo.UAUCAnalyticManhours", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCAnalyticManhours", new[] { "InsertedById" });
            DropIndex("dbo.UAUCAnalyticManhours", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCAnalyticManhours", new[] { "LocationId" });
            DropTable("dbo.UAUCAnalyticROC",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticROC_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.UAUCAnalyticManhours",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticManhour_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
