namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddOUAUCOtherObserverTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UAUCReportOtherObserver",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    UAUCReportId = c.Guid(nullable: false),
                    UserName = c.String(),
                    UserId = c.Guid(),
                    IsRegisterUser = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCReportOtherObserver_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.UAUCReport", t => t.UAUCReportId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.UAUCReportId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCReportOtherObserver", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCReportOtherObserver", "UAUCReportId", "dbo.UAUCReport");
            DropForeignKey("dbo.UAUCReportOtherObserver", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCReportOtherObserver", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCReportOtherObserver", new[] { "InsertedById" });
            DropIndex("dbo.UAUCReportOtherObserver", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCReportOtherObserver", new[] { "UAUCReportId" });
            DropTable("dbo.UAUCReportOtherObserver",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCReportOtherObserver_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
