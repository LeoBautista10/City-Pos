namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PettyCashRequest_MgrExpenseReport_Total : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PettyCash_MgrExpenseReport", "Amount", c => c.Decimal(nullable: false, precision: 18, scale: 4, defaultValue:0));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PettyCash_MgrExpenseReport", "Amount");
        }
    }
}
