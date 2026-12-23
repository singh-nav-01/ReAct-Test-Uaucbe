namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddColumnActivityandcolumnResumptionAuthorityUAUCReport : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MDActivity",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(nullable: false),
                    Description = c.String(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    TypeLevel = c.String(),
                    MDEnterpriseId = c.Guid(nullable: false),
                    ParentEnterpriseActivityId = c.Guid(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDActivity_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            AddColumn("dbo.UAUCReport", "ResumptionAuthorityId", c => c.Guid());
            AddColumn("dbo.UAUCReport", "ResumptionAuthorityDate", c => c.DateTime());
        }

        public override void Down()
        {
            DropForeignKey("dbo.MDActivity", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDActivity", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.MDActivity", new[] { "UpdatedById" });
            DropIndex("dbo.MDActivity", new[] { "InsertedById" });
            DropIndex("dbo.MDActivity", new[] { "IsDeleted" });
            DropColumn("dbo.UAUCReport", "ResumptionAuthorityDate");
            DropColumn("dbo.UAUCReport", "ResumptionAuthorityId");
            DropTable("dbo.MDActivity",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDActivity_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
