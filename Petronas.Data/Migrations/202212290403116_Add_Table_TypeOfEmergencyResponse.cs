namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class Add_Table_TypeOfEmergencyResponse : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MDTypeOfEmergencyResponse",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDTypeOfEmergencyResponse_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);


            //init data
            Sql(@"IF ((SELECT COUNT(*) FROM MDTypeOfEmergencyResponse) = 0)
                BEGIN
                    INSERT INTO MDTypeOfEmergencyResponse ([Id],[Name],[Description],[IsActive],[IsDeleted],[InsertedById],[InsertedAt],[UpdatedById],[UpdatedAt])
                        VALUES (NEWID(),N'Non-Emergency',N'Non-Emergency',1,0,'00000000-0000-0000-0000-000000000000',GETDATE(),'00000000-0000-0000-0000-000000000000',GETDATE())

                   INSERT INTO MDTypeOfEmergencyResponse ([Id],[Name],[Description],[IsActive],[IsDeleted],[InsertedById],[InsertedAt],[UpdatedById],[UpdatedAt])
                        VALUES (NEWID(),N'Tier 1',N'Tier 1',1,0,'00000000-0000-0000-0000-000000000000',GETDATE(),'00000000-0000-0000-0000-000000000000',GETDATE())

                    INSERT INTO MDTypeOfEmergencyResponse ([Id],[Name],[Description],[IsActive],[IsDeleted],[InsertedById],[InsertedAt],[UpdatedById],[UpdatedAt])
                        VALUES (NEWID(),N'Tier 2',N'Tier 2',1,0,'00000000-0000-0000-0000-000000000000',GETDATE(),'00000000-0000-0000-0000-000000000000',GETDATE())

                    INSERT INTO MDTypeOfEmergencyResponse ([Id],[Name],[Description],[IsActive],[IsDeleted],[InsertedById],[InsertedAt],[UpdatedById],[UpdatedAt])
                        VALUES (NEWID(),N'Tier 3',N'Tier 3',1,0,'00000000-0000-0000-0000-000000000000',GETDATE(),'00000000-0000-0000-0000-000000000000',GETDATE())
                 END");
        }

        public override void Down()
        {
            DropForeignKey("dbo.MDTypeOfEmergencyResponse", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDTypeOfEmergencyResponse", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.MDTypeOfEmergencyResponse", new[] { "UpdatedById" });
            DropIndex("dbo.MDTypeOfEmergencyResponse", new[] { "InsertedById" });
            DropIndex("dbo.MDTypeOfEmergencyResponse", new[] { "IsDeleted" });
            DropTable("dbo.MDTypeOfEmergencyResponse",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDTypeOfEmergencyResponse_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
