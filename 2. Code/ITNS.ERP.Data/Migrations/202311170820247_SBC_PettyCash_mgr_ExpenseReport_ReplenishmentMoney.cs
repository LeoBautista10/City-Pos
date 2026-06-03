namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PettyCash_mgr_ExpenseReport_ReplenishmentMoney : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PettyCash_MgrExpenseReport", "ReplenishmentCompleted", c => c.Boolean());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PettyCash_MgrExpenseReport", "ReplenishmentCompleted");
        }
    }
}
