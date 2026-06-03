namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Add_PettyCashRequest_ManagerExpenseCheck : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PettyCashRequests", "ManagerExpenseCheck", c => c.Boolean());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PettyCashRequests", "ManagerExpenseCheck");
        }
    }
}
