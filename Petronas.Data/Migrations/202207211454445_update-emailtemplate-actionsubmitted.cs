namespace Petronas.Data.Migrations
{

    public partial class updateemailtemplateactionsubmitted : DbMigrationBase
    {
        public override void Up()
        {
            ExecuteSqlFiles(@"Migrations\Scripts\20220721_EmailTemplate_Update_Action_Submitted.sql");
        }

        public override void Down()
        {
        }
    }
}
