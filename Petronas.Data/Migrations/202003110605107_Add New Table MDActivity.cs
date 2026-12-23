namespace Petronas.Data.Migrations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Infrastructure.Annotations;
    using System.Data.Entity.Migrations;
    
    public partial class AddNewTableMDActivity : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MDActivities",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(),
                        Description = c.String(),
                        IsApplyAllOpu = c.Boolean(nullable: false),
                        MDEnterpriseIds = c.String(),
                        IsActive = c.Boolean(nullable: false),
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
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MDActivities", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDActivities", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.MDActivities", new[] { "UpdatedById" });
            DropIndex("dbo.MDActivities", new[] { "InsertedById" });
            DropIndex("dbo.MDActivities", new[] { "IsDeleted" });
            DropTable("dbo.MDActivities",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDActivity_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
