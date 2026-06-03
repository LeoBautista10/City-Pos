namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PettyCashExpenseReport_ReturnCash : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PettyCashRequestsExpenseReport", "ReturnCash", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_PettyCashRequestsExpenseReport", "AmountToBeReturned", c => c.Decimal(precision: 18, scale: 4));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PettyCashRequestsExpenseReport", "AmountToBeReturned");
            DropColumn("dbo.Tb_PettyCashRequestsExpenseReport", "ReturnCash");
        }
    }
}
