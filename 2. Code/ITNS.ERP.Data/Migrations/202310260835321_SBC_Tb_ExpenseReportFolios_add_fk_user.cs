namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_ExpenseReportFolios_add_fk_user : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PettyCashRequestsExpenseReport", "User_AuthorizerId_FK", c => c.Int());
            AddColumn("dbo.Tb_PettyCashRequestsExpenseReport", "CommentsAuthorization", c => c.String(maxLength: 300));
            CreateIndex("dbo.Tb_PettyCashRequestsExpenseReport", "User_AuthorizerId_FK");
            AddForeignKey("dbo.Tb_PettyCashRequestsExpenseReport", "User_AuthorizerId_FK", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PettyCashRequestsExpenseReport", "User_AuthorizerId_FK", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_PettyCashRequestsExpenseReport", new[] { "User_AuthorizerId_FK" });
            DropColumn("dbo.Tb_PettyCashRequestsExpenseReport", "CommentsAuthorization");
            DropColumn("dbo.Tb_PettyCashRequestsExpenseReport", "User_AuthorizerId_FK");
        }
    }
}
