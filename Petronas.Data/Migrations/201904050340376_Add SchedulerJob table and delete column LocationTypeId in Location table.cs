namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddSchedulerJobtableanddeletecolumnLocationTypeIdinLocationtable : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.MDLocation", "LocationTypeId", "dbo.EnumerationItem");
            DropIndex("dbo.MDLocation", new[] { "LocationTypeId" });
            CreateTable(
                "dbo.SchedulerJobs",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Status = c.String(maxLength: 10),
                    RunningTime = c.DateTime(nullable: false),
                    RecordId = c.Guid(nullable: false),
                    RecordType = c.String(),
                    RecordAction = c.String(maxLength: 50),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_SchedulerJob_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            DropColumn("dbo.MDLocation", "LocationTypeId");
        }

        public override void Down()
        {
            AddColumn("dbo.MDLocation", "LocationTypeId", c => c.Guid(nullable: false));
            DropForeignKey("dbo.SchedulerJobs", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.SchedulerJobs", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.SchedulerJobs", new[] { "UpdatedById" });
            DropIndex("dbo.SchedulerJobs", new[] { "InsertedById" });
            DropIndex("dbo.SchedulerJobs", new[] { "IsDeleted" });
            DropTable("dbo.SchedulerJobs",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_SchedulerJob_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            CreateIndex("dbo.MDLocation", "LocationTypeId");
            AddForeignKey("dbo.MDLocation", "LocationTypeId", "dbo.EnumerationItem", "Id");
        }
    }
}
