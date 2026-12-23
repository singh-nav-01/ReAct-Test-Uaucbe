namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class Fix_Migration_Conflict : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MDElement",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    OriginalWord = c.String(),
                    Tag = c.String(),
                    RootWord = c.String(),
                    Element = c.String(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDElement_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.MDKeywordMapping",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    MDKeywordId = c.Guid(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDKeywordMapping_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.MDKeyword", t => t.MDKeywordId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.MDKeywordId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.MDKeyword",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Type = c.String(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDKeyword_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.UAUCReportElement",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    UAUCReportId = c.Guid(nullable: false),
                    ElementName = c.String(),
                    RootWord = c.String(),
                    ElementId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCReportElement_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.MDElement", t => t.ElementId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.UAUCReport", t => t.UAUCReportId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.UAUCReportId)
                .Index(t => t.ElementId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCReportElement", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCReportElement", "UAUCReportId", "dbo.UAUCReport");
            DropForeignKey("dbo.UAUCReportElement", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCReportElement", "ElementId", "dbo.MDElement");
            DropForeignKey("dbo.MDKeywordMapping", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDKeyword", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDKeywordMapping", "MDKeywordId", "dbo.MDKeyword");
            DropForeignKey("dbo.MDKeyword", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDKeywordMapping", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDElement", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDElement", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCReportElement", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCReportElement", new[] { "InsertedById" });
            DropIndex("dbo.UAUCReportElement", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCReportElement", new[] { "ElementId" });
            DropIndex("dbo.UAUCReportElement", new[] { "UAUCReportId" });
            DropIndex("dbo.MDKeyword", new[] { "UpdatedById" });
            DropIndex("dbo.MDKeyword", new[] { "InsertedById" });
            DropIndex("dbo.MDKeyword", new[] { "IsDeleted" });
            DropIndex("dbo.MDKeywordMapping", new[] { "UpdatedById" });
            DropIndex("dbo.MDKeywordMapping", new[] { "InsertedById" });
            DropIndex("dbo.MDKeywordMapping", new[] { "IsDeleted" });
            DropIndex("dbo.MDKeywordMapping", new[] { "MDKeywordId" });
            DropIndex("dbo.MDElement", new[] { "UpdatedById" });
            DropIndex("dbo.MDElement", new[] { "InsertedById" });
            DropIndex("dbo.MDElement", new[] { "IsDeleted" });
            DropTable("dbo.UAUCReportElement",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCReportElement_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.MDKeyword",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDKeyword_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.MDKeywordMapping",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDKeywordMapping_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.MDElement",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDElement_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
