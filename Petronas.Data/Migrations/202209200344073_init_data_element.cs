namespace Petronas.Data.Migrations
{

    public partial class init_data_element : DbMigrationBase
    {
        public override void Up()
        {
            ExecuteSqlFiles(@"Migrations\Scripts\20220920_Init_Data_Element.sql");
        }

        public override void Down()
        {
        }
    }
}
