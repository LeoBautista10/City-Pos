namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_Assets_Des_Ori_Manager : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_AssetsTemExist", "Des_Admin_UserManagerId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_AssetsTemExist", "Ori_Admin_UserManagerId_FK", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_AssetsTemExist", new[] { "Ori_Admin_UserManagerId_FK" });
            DropIndex("dbo.Tb_AssetsTemExist", new[] { "Des_Admin_UserManagerId_FK" });
            AddColumn("dbo.Tb_AssetsTemExist", "Ori_AssetsManagerId_FK", c => c.Int(nullable: false,defaultValue:1));
            AddColumn("dbo.Tb_AssetsTemExist", "Des_AssetsManagerId_FK", c => c.Int(nullable: false,defaultValue:1));
            DropColumn("dbo.Tb_AssetsTemExist", "Ori_Admin_UserManagerId_FK");
            DropColumn("dbo.Tb_AssetsTemExist", "Des_Admin_UserManagerId_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_AssetsTemExist", "Des_Admin_UserManagerId_FK", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_AssetsTemExist", "Ori_Admin_UserManagerId_FK", c => c.Int(nullable: false));
            DropColumn("dbo.Tb_AssetsTemExist", "Des_AssetsManagerId_FK");
            DropColumn("dbo.Tb_AssetsTemExist", "Ori_AssetsManagerId_FK");
            CreateIndex("dbo.Tb_AssetsTemExist", "Des_Admin_UserManagerId_FK");
            CreateIndex("dbo.Tb_AssetsTemExist", "Ori_Admin_UserManagerId_FK");
            AddForeignKey("dbo.Tb_AssetsTemExist", "Ori_Admin_UserManagerId_FK", "dbo.Tb_Admin_User", "Id");
            AddForeignKey("dbo.Tb_AssetsTemExist", "Des_Admin_UserManagerId_FK", "dbo.Tb_Admin_User", "Id");
        }
    }
}
