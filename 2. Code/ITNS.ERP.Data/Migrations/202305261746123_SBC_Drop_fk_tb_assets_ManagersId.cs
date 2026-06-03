namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Drop_fk_tb_assets_ManagersId : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Assets", "Admin_UserManagerId_FK", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_Assets", new[] { "Admin_UserManagerId_FK" });
            DropColumn("dbo.Tb_Assets", "Admin_UserManagerId_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Assets", "Admin_UserManagerId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Assets", "Admin_UserManagerId_FK");
            AddForeignKey("dbo.Tb_Assets", "Admin_UserManagerId_FK", "dbo.Tb_Admin_User", "Id");
        }
    }
}
