namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_ExpenseReportFolios_add_DateAuthorization : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PettyCashRequestsExpenseReport", "DateAuthorization", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PettyCashRequestsExpenseReport", "DateAuthorization");
        }
    }
}
