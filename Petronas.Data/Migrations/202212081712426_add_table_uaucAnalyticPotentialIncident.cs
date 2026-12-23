namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class add_table_uaucAnalyticPotentialIncident : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UAUCAnalyticPotentialIncident",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    IllnessInjury = c.Boolean(),
                    FireExplosion = c.Boolean(),
                    Lopc = c.Boolean(),
                    PotentialZetoId = c.Guid(),
                    DescTranslated = c.String(),
                    SubmittedDate = c.DateTime(),
                    ObservationDateTime = c.DateTime(),
                    IsNearMiss = c.Boolean(),
                    ReportNo = c.String(),
                    LocationId = c.Guid(),
                    ExactLocation = c.String(),
                    Observation = c.String(),
                    HazardDescription = c.String(),
                    IsUnsafeAct = c.Boolean(),
                    IsUnsafeCondition = c.Boolean(),
                    HazardClassification = c.String(),
                    Checklist = c.String(),
                    Status = c.String(),
                    BuId = c.Guid(),
                    ActivityNames = c.String(),
                    ParentChecklistNames = c.String(),
                    IncidentCategory = c.String(),
                    OpuId = c.Guid(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticPotentialIncident_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.UAUCAnalyticZeto", t => t.PotentialZetoId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.PotentialZetoId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCAnalyticPotentialIncident", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCAnalyticPotentialIncident", "PotentialZetoId", "dbo.UAUCAnalyticZeto");
            DropForeignKey("dbo.UAUCAnalyticPotentialIncident", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCAnalyticPotentialIncident", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCAnalyticPotentialIncident", new[] { "InsertedById" });
            DropIndex("dbo.UAUCAnalyticPotentialIncident", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCAnalyticPotentialIncident", new[] { "PotentialZetoId" });
            DropTable("dbo.UAUCAnalyticPotentialIncident",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticPotentialIncident_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
