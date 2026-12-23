namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class Add_Investigation_RootCause_UAUC : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UAUCInvestigation",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    UAUCReportId = c.Guid(nullable: false),
                    AnswerOne = c.String(),
                    AnswerTwo = c.String(),
                    AnswerThree = c.String(),
                    AnswerFour = c.String(),
                    AnswerFive = c.String(),
                    InvestigationRootCause = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCInvestigation_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.UAUCReport", t => t.UAUCReportId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.UAUCReportId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.UAUCRootCauseCategory",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    UAUCReportId = c.Guid(nullable: false),
                    RootCause = c.String(),
                    OthersRootCause = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCRootCauseCategory_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.UAUCReport", t => t.UAUCReportId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.UAUCReportId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            AddColumn("dbo.UAUCReport", "IsHighPotential", c => c.Boolean());
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCRootCauseCategory", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCRootCauseCategory", "UAUCReportId", "dbo.UAUCReport");
            DropForeignKey("dbo.UAUCRootCauseCategory", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCInvestigation", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCInvestigation", "UAUCReportId", "dbo.UAUCReport");
            DropForeignKey("dbo.UAUCInvestigation", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCRootCauseCategory", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCRootCauseCategory", new[] { "InsertedById" });
            DropIndex("dbo.UAUCRootCauseCategory", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCRootCauseCategory", new[] { "UAUCReportId" });
            DropIndex("dbo.UAUCInvestigation", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCInvestigation", new[] { "InsertedById" });
            DropIndex("dbo.UAUCInvestigation", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCInvestigation", new[] { "UAUCReportId" });
            DropColumn("dbo.UAUCReport", "IsHighPotential");
            DropTable("dbo.UAUCRootCauseCategory",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCRootCauseCategory_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.UAUCInvestigation",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCInvestigation_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
