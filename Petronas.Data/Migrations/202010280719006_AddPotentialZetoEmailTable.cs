namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddPotentialZetoEmailTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UAUCPotentialZetoEmail",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    PotentialZetoId = c.Guid(),
                    Observation = c.String(),
                    LocationId = c.Guid(),
                    CorrectionImmediateAction = c.String(),
                    ReporterId = c.Guid(),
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
                    { "DynamicFilter_UAUCPotentialZetoEmail_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.MDLocation", t => t.LocationId)
                .ForeignKey("dbo.UAUCAnalyticZeto", t => t.PotentialZetoId)
                .ForeignKey("dbo.UAUCReport", t => t.ReporterId)
                .ForeignKey("dbo.AspNetUsers", t => t.SuperiorLevel1Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.PotentialZetoId)
                .Index(t => t.LocationId)
                .Index(t => t.ReporterId)
                .Index(t => t.SuperiorLevel1Id)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCPotentialZetoEmail", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCPotentialZetoEmail", "SuperiorLevel1Id", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCPotentialZetoEmail", "ReporterId", "dbo.UAUCReport");
            DropForeignKey("dbo.UAUCPotentialZetoEmail", "PotentialZetoId", "dbo.UAUCAnalyticZeto");
            DropForeignKey("dbo.UAUCPotentialZetoEmail", "LocationId", "dbo.MDLocation");
            DropForeignKey("dbo.UAUCPotentialZetoEmail", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCPotentialZetoEmail", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCPotentialZetoEmail", new[] { "InsertedById" });
            DropIndex("dbo.UAUCPotentialZetoEmail", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCPotentialZetoEmail", new[] { "SuperiorLevel1Id" });
            DropIndex("dbo.UAUCPotentialZetoEmail", new[] { "ReporterId" });
            DropIndex("dbo.UAUCPotentialZetoEmail", new[] { "LocationId" });
            DropIndex("dbo.UAUCPotentialZetoEmail", new[] { "PotentialZetoId" });
            DropTable("dbo.UAUCPotentialZetoEmail",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCPotentialZetoEmail_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
