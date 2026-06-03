namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_ExpenseReport_add_user : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Tb_PettyCashRequestsExpenseReport", "Created_User");
            AddForeignKey("dbo.Tb_PettyCashRequestsExpenseReport", "Created_User", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PettyCashRequestsExpenseReport", "Created_User", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_PettyCashRequestsExpenseReport", new[] { "Created_User" });
        }
    }
}
