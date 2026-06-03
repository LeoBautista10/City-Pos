namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_TB_User_PasswordChangeRequired : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Admin_User", "PasswordChangeRequired", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Admin_User", "PasswordChangeRequired");
        }
    }
}
