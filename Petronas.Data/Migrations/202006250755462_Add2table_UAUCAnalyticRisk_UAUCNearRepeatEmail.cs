namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class Add2table_UAUCAnalyticRisk_UAUCNearRepeatEmail : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UAUCAnalyticRisk",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    LocationId = c.Guid(),
                    Date = c.DateTime(nullable: false),
                    Count = c.Int(),
                    Day30MA = c.Single(nullable: false),
                    Day30STD = c.Single(nullable: false),
                    LowerBand = c.Single(nullable: false),
                    UpperBand = c.Single(nullable: false),
                    Change = c.Int(),
                    Above = c.Int(),
                    High = c.Int(),
                    Risk = c.Int(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticRisk_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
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
                "dbo.UAUCNearRepeatEmail",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Date = c.DateTime(nullable: false),
                    RID = c.Int(),
                    Observation = c.String(),
                    Duplicate = c.Int(),
                    LocationId = c.Guid(),
                    CorrectionImmediateAction = c.String(),
                    Reporter = c.String(),
                    Email = c.String(maxLength: 255),
                    SuperiorLevel1Id = c.Guid(),
                    SuperiorEmail = c.String(maxLength: 255),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCNearRepeatEmail_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.MDLocation", t => t.LocationId)
                .ForeignKey("dbo.AspNetUsers", t => t.SuperiorLevel1Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.LocationId)
                .Index(t => t.SuperiorLevel1Id)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCNearRepeatEmail", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCNearRepeatEmail", "SuperiorLevel1Id", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCNearRepeatEmail", "LocationId", "dbo.MDLocation");
            DropForeignKey("dbo.UAUCNearRepeatEmail", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCAnalyticRisk", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCAnalyticRisk", "LocationId", "dbo.MDLocation");
            DropForeignKey("dbo.UAUCAnalyticRisk", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCNearRepeatEmail", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCNearRepeatEmail", new[] { "InsertedById" });
            DropIndex("dbo.UAUCNearRepeatEmail", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCNearRepeatEmail", new[] { "SuperiorLevel1Id" });
            DropIndex("dbo.UAUCNearRepeatEmail", new[] { "LocationId" });
            DropIndex("dbo.UAUCAnalyticRisk", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCAnalyticRisk", new[] { "InsertedById" });
            DropIndex("dbo.UAUCAnalyticRisk", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCAnalyticRisk", new[] { "LocationId" });
            DropTable("dbo.UAUCNearRepeatEmail",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCNearRepeatEmail_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.UAUCAnalyticRisk",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticRisk_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
