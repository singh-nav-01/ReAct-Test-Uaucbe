namespace Petronas.Data.Migrations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Infrastructure.Annotations;
    using System.Data.Entity.Migrations;
    
    public partial class AddMdChecklistTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MDChecklist",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 100),
                        Description = c.String(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        Type = c.String(),
                        ParentId = c.Guid(),
                        MDEnterpriseId = c.Guid(nullable: false),
                        IsDeleted = c.Boolean(nullable: false),
                        InsertedById = c.Guid(nullable: false),
                        InsertedAt = c.DateTime(nullable: false),
                        UpdatedById = c.Guid(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDCheckList_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.MDChecklist", t => t.ParentId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.ParentId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MDChecklist", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDChecklist", "ParentId", "dbo.MDChecklist");
            DropForeignKey("dbo.MDChecklist", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.MDChecklist", new[] { "UpdatedById" });
            DropIndex("dbo.MDChecklist", new[] { "InsertedById" });
            DropIndex("dbo.MDChecklist", new[] { "IsDeleted" });
            DropIndex("dbo.MDChecklist", new[] { "ParentId" });
            DropTable("dbo.MDChecklist",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDCheckList_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
