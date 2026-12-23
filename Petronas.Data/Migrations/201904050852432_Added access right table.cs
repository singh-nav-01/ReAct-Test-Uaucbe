namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class Addedaccessrighttable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MDAccessRights",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    AccessBit = c.Binary(),
                    Module = c.String(),
                    Sequence = c.Int(nullable: false),
                    Category = c.String(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                    ApplicationRole_Id = c.Guid(),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDAccessRight_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .ForeignKey("dbo.AspNetRoles", t => t.ApplicationRole_Id)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById)
                .Index(t => t.ApplicationRole_Id);

            AddColumn("dbo.WorkflowActor", "IsFilterByMdEnterprise", c => c.Boolean(nullable: false));
            AddColumn("dbo.WorkflowState", "DefaultMode", c => c.Int(nullable: false));
        }

        public override void Down()
        {
            DropForeignKey("dbo.MDAccessRights", "ApplicationRole_Id", "dbo.AspNetRoles");
            DropForeignKey("dbo.MDAccessRights", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDAccessRights", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.MDAccessRights", new[] { "ApplicationRole_Id" });
            DropIndex("dbo.MDAccessRights", new[] { "UpdatedById" });
            DropIndex("dbo.MDAccessRights", new[] { "InsertedById" });
            DropIndex("dbo.MDAccessRights", new[] { "IsDeleted" });
            DropColumn("dbo.WorkflowState", "DefaultMode");
            DropColumn("dbo.WorkflowActor", "IsFilterByMdEnterprise");
            DropTable("dbo.MDAccessRights",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDAccessRight_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
