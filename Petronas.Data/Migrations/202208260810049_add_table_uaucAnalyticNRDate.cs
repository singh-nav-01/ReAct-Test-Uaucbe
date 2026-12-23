namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class add_table_uaucAnalyticNRDate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UAUCAnalyticNRDate",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    SubmittedDate = c.DateTime(),
                    ObservationDateTime = c.DateTime(),
                    IllnessInjury = c.Boolean(),
                    FireExplosion = c.Boolean(),
                    Lopc = c.Boolean(),
                    PotentialZetoId = c.Guid(),
                    Rid = c.Long(),
                    Duplicate = c.Byte(),
                    UniquelyRejected = c.Byte(),
                    IsNearMiss = c.Boolean(),
                    DescTranslated = c.String(),
                    WordCount = c.Byte(),
                    ElementCount = c.Byte(),
                    PoorQuality = c.Boolean(),
                    LocationModified = c.String(),
                    SiteModified = c.String(),
                    LocLvl3 = c.String(),
                    LocLvl4 = c.String(),
                    OpuName = c.String(),
                    BussUnit = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticNRDate_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.UAUCAnalyticZeto", t => t.PotentialZetoId)
                .ForeignKey("dbo.UAUCReport", t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.Id)
                .Index(t => t.PotentialZetoId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCAnalyticNRDate", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCAnalyticNRDate", "Id", "dbo.UAUCReport");
            DropForeignKey("dbo.UAUCAnalyticNRDate", "PotentialZetoId", "dbo.UAUCAnalyticZeto");
            DropForeignKey("dbo.UAUCAnalyticNRDate", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCAnalyticNRDate", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCAnalyticNRDate", new[] { "InsertedById" });
            DropIndex("dbo.UAUCAnalyticNRDate", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCAnalyticNRDate", new[] { "PotentialZetoId" });
            DropIndex("dbo.UAUCAnalyticNRDate", new[] { "Id" });
            DropTable("dbo.UAUCAnalyticNRDate",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticNRDate_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
