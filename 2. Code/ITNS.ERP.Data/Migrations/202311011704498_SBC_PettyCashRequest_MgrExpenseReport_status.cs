namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PettyCashRequest_MgrExpenseReport_status : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PettyCash_MgrExpenseReport", "Status", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PettyCash_MgrExpenseReport", "Status");
        }
    }
}
