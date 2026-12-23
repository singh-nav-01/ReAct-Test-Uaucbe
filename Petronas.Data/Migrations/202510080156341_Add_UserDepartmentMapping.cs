namespace Petronas.Data.Migrations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Infrastructure.Annotations;
    using System.Data.Entity.Migrations;
    
    public partial class Add_UserDepartmentMapping : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UserDepartmentMapping",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        UserId = c.Guid(nullable: false),
                        DepartmentId = c.Guid(),
                        EnterpriseId = c.Guid(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        IsDeleted = c.Boolean(nullable: false),
                        InsertedById = c.Guid(nullable: false),
                        InsertedAt = c.DateTime(nullable: false),
                        UpdatedById = c.Guid(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UserDepartmentMapping_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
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
            DropForeignKey("dbo.UserDepartmentMapping", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UserDepartmentMapping", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.UserDepartmentMapping", new[] { "UpdatedById" });
            DropIndex("dbo.UserDepartmentMapping", new[] { "InsertedById" });
            DropIndex("dbo.UserDepartmentMapping", new[] { "IsDeleted" });
            DropTable("dbo.UserDepartmentMapping",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UserDepartmentMapping_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
