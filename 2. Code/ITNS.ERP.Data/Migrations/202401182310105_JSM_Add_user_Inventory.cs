namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_user_Inventory : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Tb_Inv_Inventory", "Created_User");
            AddForeignKey("dbo.Tb_Inv_Inventory", "Created_User", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Inv_Inventory", "Created_User", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_Inv_Inventory", new[] { "Created_User" });
        }
    }
}
