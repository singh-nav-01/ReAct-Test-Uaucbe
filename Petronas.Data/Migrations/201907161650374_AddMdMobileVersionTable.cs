namespace Petronas.Data.Migrations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Infrastructure.Annotations;
    using System.Data.Entity.Migrations;
    
    public partial class AddMdMobileVersionTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MDMobileVersion",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Platform = c.String(),
                        Version = c.String(),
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
                    { "DynamicFilter_MDMobileVersion_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);
            
            AddColumn("dbo.UAUCReport", "LevelId", c => c.Guid());
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MDMobileVersion", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDMobileVersion", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.MDMobileVersion", new[] { "UpdatedById" });
            DropIndex("dbo.MDMobileVersion", new[] { "InsertedById" });
            DropIndex("dbo.MDMobileVersion", new[] { "IsDeleted" });
            DropColumn("dbo.UAUCReport", "LevelId");
            DropTable("dbo.MDMobileVersion",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDMobileVersion_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
