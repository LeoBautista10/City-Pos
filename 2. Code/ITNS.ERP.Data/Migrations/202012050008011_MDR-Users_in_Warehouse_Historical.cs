namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRUsers_in_Warehouse_Historical : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Tb_WHS_Warehouse_Historical", "Created_User");
            CreateIndex("dbo.Tb_WHS_Warehouse_Historical", "Modified_User");
            AddForeignKey("dbo.Tb_WHS_Warehouse_Historical", "Created_User", "dbo.Tb_Admin_User", "Id");
            AddForeignKey("dbo.Tb_WHS_Warehouse_Historical", "Modified_User", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_WHS_Warehouse_Historical", "Modified_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_WHS_Warehouse_Historical", "Created_User", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_WHS_Warehouse_Historical", new[] { "Modified_User" });
            DropIndex("dbo.Tb_WHS_Warehouse_Historical", new[] { "Created_User" });
        }
    }
}
