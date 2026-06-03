namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_mrg_authorization_data : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_PettyCash_MgrExpenseReport", new[] { "Created_User" });
            AddColumn("dbo.Tb_PettyCash_MgrExpenseReport", "UserAuthorizationId_Fk", c => c.Int());
            AddColumn("dbo.Tb_PettyCash_MgrExpenseReport", "CommentsAuthorization", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_PettyCash_MgrExpenseReport", "DateAuthorization", c => c.DateTime());
            AlterColumn("dbo.Tb_PettyCash_MgrExpenseReport", "Comments", c => c.String(maxLength: 300));
            CreateIndex("dbo.Tb_PettyCash_MgrExpenseReport", "UserAuthorizationId_Fk");
            CreateIndex("dbo.Tb_PettyCash_MgrExpenseReport", "Created_User");
            AddForeignKey("dbo.Tb_PettyCash_MgrExpenseReport", "UserAuthorizationId_Fk", "dbo.Tb_Admin_User", "Id");
            AddForeignKey("dbo.Tb_PettyCash_MgrExpenseReport", "Created_User", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PettyCash_MgrExpenseReport", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_PettyCash_MgrExpenseReport", "UserAuthorizationId_Fk", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_PettyCash_MgrExpenseReport", new[] { "Created_User" });
            DropIndex("dbo.Tb_PettyCash_MgrExpenseReport", new[] { "UserAuthorizationId_Fk" });
            AlterColumn("dbo.Tb_PettyCash_MgrExpenseReport", "Comments", c => c.String(maxLength: 600));
            DropColumn("dbo.Tb_PettyCash_MgrExpenseReport", "DateAuthorization");
            DropColumn("dbo.Tb_PettyCash_MgrExpenseReport", "CommentsAuthorization");
            DropColumn("dbo.Tb_PettyCash_MgrExpenseReport", "UserAuthorizationId_Fk");
            CreateIndex("dbo.Tb_PettyCash_MgrExpenseReport", "Created_User");
        }
    }
}
