namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Add_Data_Compusory_Setting : DbMigration
    {
        public override void Up()
        {
            Sql(@"IF ((SELECT COUNT(*) FROM MDCompulsorySetting) = 0)
                BEGIN
                    INSERT [dbo].[MDCompulsorySetting] ([Id], [Name], [Type], [IsCompulsory], [IsActive], [IsDeleted], [InsertedById], [InsertedAt], [UpdatedById], [UpdatedAt], [EnterpriseId]) VALUES (NEWID(), N'Company', N'Safe Act', 0, 1, 0, N'00000000-0000-0000-0000-000000000000', GETDATE(), N'00000000-0000-0000-0000-000000000000',  GETDATE(), N'b88b405c-498d-4e6a-89ad-6635a5d7dd83')

                    INSERT [dbo].[MDCompulsorySetting] ([Id], [Name], [Type], [IsCompulsory], [IsActive], [IsDeleted], [InsertedById], [InsertedAt], [UpdatedById], [UpdatedAt], [EnterpriseId]) VALUES (NEWID(), N'Department', N'Safe Act,Unsafe Act,Unsafe Condition,Remote Work (Work From Home)', 0, 1, 0, N'00000000-0000-0000-0000-000000000000', GETDATE(), N'00000000-0000-0000-0000-000000000000',  GETDATE(), N'b88b405c-498d-4e6a-89ad-6635a5d7dd83')
                END");

        }

        public override void Down()
        {
        }
    }
}
