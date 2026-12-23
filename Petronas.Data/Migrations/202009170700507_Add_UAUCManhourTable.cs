namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class Add_UAUCManhourTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UAUCManhour",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    ReportNo = c.String(),
                    Month = c.Byte(nullable: false),
                    Year = c.Int(nullable: false),
                    Status = c.String(),
                    Kpi = c.String(),
                    KpiValue = c.Decimal(precision: 18, scale: 2),
                    OpuId = c.Guid(),
                    BuId = c.Guid(),
                    MARSUpdatedAt = c.DateTime(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCManhour_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.MDEnterprise", t => t.BuId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.MDEnterprise", t => t.OpuId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.OpuId)
                .Index(t => t.BuId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCManhour", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCManhour", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("dbo.UAUCManhour", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCManhour", "BuId", "dbo.MDEnterprise");
            DropIndex("dbo.UAUCManhour", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCManhour", new[] { "InsertedById" });
            DropIndex("dbo.UAUCManhour", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCManhour", new[] { "BuId" });
            DropIndex("dbo.UAUCManhour", new[] { "OpuId" });
            DropTable("dbo.UAUCManhour",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCManhour_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
