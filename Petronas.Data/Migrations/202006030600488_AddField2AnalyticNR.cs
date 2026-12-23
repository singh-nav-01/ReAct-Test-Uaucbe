namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddField2AnalyticNR : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UAUCAnalyticNR",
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
                    { "DynamicFilter_UAUCAnalyticNR_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.UAUCAnalyticZeto", t => t.PotentialZetoId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.UAUCReport", t => t.Id)
                .Index(t => t.Id)
                .Index(t => t.PotentialZetoId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            AddColumn("dbo.UAUCAnalytic", "Duplicate", c => c.Byte());
            AddColumn("dbo.UAUCAnalytic", "UniquelyRejected", c => c.Byte());
            DropColumn("dbo.UAUCAnalytic", "Type");
        }

        public override void Down()
        {
            AddColumn("dbo.UAUCAnalytic", "Type", c => c.Int());
            DropForeignKey("dbo.UAUCAnalyticNR", "Id", "dbo.UAUCReport");
            DropForeignKey("dbo.UAUCAnalyticNR", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCAnalyticNR", "PotentialZetoId", "dbo.UAUCAnalyticZeto");
            DropForeignKey("dbo.UAUCAnalyticNR", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCAnalyticNR", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCAnalyticNR", new[] { "InsertedById" });
            DropIndex("dbo.UAUCAnalyticNR", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCAnalyticNR", new[] { "PotentialZetoId" });
            DropIndex("dbo.UAUCAnalyticNR", new[] { "Id" });
            DropColumn("dbo.UAUCAnalytic", "UniquelyRejected");
            DropColumn("dbo.UAUCAnalytic", "Duplicate");
            DropTable("dbo.UAUCAnalyticNR",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCAnalyticNR_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
