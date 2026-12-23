namespace Petronas.Data.Migrations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Infrastructure.Annotations;
    using System.Data.Entity.Migrations;
    
    public partial class Petronas2 : DbMigration
    {
        public override void Up()
        {
            //DropForeignKey("dbo.MDChecklist", "InsertedById", "dbo.AspNetUsers");
            //DropForeignKey("dbo.MDChecklist", "ParentId", "dbo.MDChecklist");
            //DropForeignKey("dbo.MDChecklist", "UpdatedById", "dbo.AspNetUsers");
            //DropIndex("dbo.MDChecklist", new[] { "ParentId" });
            //DropIndex("dbo.MDChecklist", new[] { "IsDeleted" });
            //DropIndex("dbo.MDChecklist", new[] { "InsertedById" });
            //DropIndex("dbo.MDChecklist", new[] { "UpdatedById" });
            //DropTable("dbo.MDChecklist",
            //    removedAnnotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_MDCheckList_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    });
        }
        
        public override void Down()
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
                .PrimaryKey(t => t.Id);
            
            CreateIndex("dbo.MDChecklist", "UpdatedById");
            CreateIndex("dbo.MDChecklist", "InsertedById");
            CreateIndex("dbo.MDChecklist", "IsDeleted");
            CreateIndex("dbo.MDChecklist", "ParentId");
            AddForeignKey("dbo.MDChecklist", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.MDChecklist", "ParentId", "dbo.MDChecklist", "Id");
            AddForeignKey("dbo.MDChecklist", "InsertedById", "dbo.AspNetUsers", "Id");
        }
    }
}
