namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class Petronas3 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MDCheckListInterpriseMapping",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 100),
                    Description = c.String(nullable: false),
                    MDEnterpriseId = c.Guid(),
                    CheckListId = c.Guid(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDCheckListInterpriseMapping_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.MDChecklist", t => t.CheckListId)
                .ForeignKey("dbo.MDEnterprise", t => t.MDEnterpriseId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.MDEnterpriseId)
                .Index(t => t.CheckListId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

        }

        public override void Down()
        {
            DropForeignKey("dbo.MDCheckListInterpriseMapping", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDCheckListInterpriseMapping", "MDEnterpriseId", "dbo.MDEnterprise");
            DropForeignKey("dbo.MDCheckListInterpriseMapping", "CheckListId", "dbo.MDChecklist");
            DropForeignKey("dbo.MDCheckListInterpriseMapping", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.MDCheckListInterpriseMapping", new[] { "UpdatedById" });
            DropIndex("dbo.MDCheckListInterpriseMapping", new[] { "InsertedById" });
            DropIndex("dbo.MDCheckListInterpriseMapping", new[] { "IsDeleted" });
            DropIndex("dbo.MDCheckListInterpriseMapping", new[] { "CheckListId" });
            DropIndex("dbo.MDCheckListInterpriseMapping", new[] { "MDEnterpriseId" });
            DropTable("dbo.MDCheckListInterpriseMapping",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDCheckListInterpriseMapping_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
