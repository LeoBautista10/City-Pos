namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_UserVirtual_Maintenance : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Tb_MA_Maintenance", "Created_User");
            AddForeignKey("dbo.Tb_MA_Maintenance", "Created_User", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_MA_Maintenance", "Created_User", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_MA_Maintenance", new[] { "Created_User" });
        }
    }
}
