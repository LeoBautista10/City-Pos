namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_AssetsServices_remove_fk_users : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_AssetsServices", "Admin_UserManagerId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_AssetsServices", "Admin_UserNotificationId_FK", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_AssetsServices", new[] { "Admin_UserManagerId_FK" });
            DropIndex("dbo.Tb_AssetsServices", new[] { "Admin_UserNotificationId_FK" });
            AddColumn("dbo.Tb_AssetsServices", "Assets_UserManagerId_FK", c => c.Int(nullable: false,defaultValue:1));
            AddColumn("dbo.Tb_AssetsServices", "Assets_UserNotificationId_FK", c => c.Int(nullable: false,defaultValue:1));
            DropColumn("dbo.Tb_AssetsServices", "Admin_UserManagerId_FK");
            DropColumn("dbo.Tb_AssetsServices", "Admin_UserNotificationId_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_AssetsServices", "Admin_UserNotificationId_FK", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_AssetsServices", "Admin_UserManagerId_FK", c => c.Int(nullable: false));
            DropColumn("dbo.Tb_AssetsServices", "Assets_UserNotificationId_FK");
            DropColumn("dbo.Tb_AssetsServices", "Assets_UserManagerId_FK");
            CreateIndex("dbo.Tb_AssetsServices", "Admin_UserNotificationId_FK");
            CreateIndex("dbo.Tb_AssetsServices", "Admin_UserManagerId_FK");
            AddForeignKey("dbo.Tb_AssetsServices", "Admin_UserNotificationId_FK", "dbo.Tb_Admin_User", "Id");
            AddForeignKey("dbo.Tb_AssetsServices", "Admin_UserManagerId_FK", "dbo.Tb_Admin_User", "Id");
        }
    }
}
