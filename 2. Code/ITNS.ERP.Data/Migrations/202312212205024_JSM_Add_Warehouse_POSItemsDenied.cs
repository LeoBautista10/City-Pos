namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_Warehouse_POSItemsDenied : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_POSItems_Denied", "Cat_WarehouseId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_POSItems_Denied", "Cat_WarehouseId_FK");
            AddForeignKey("dbo.Tb_POSItems_Denied", "Cat_WarehouseId_FK", "dbo.Tb_WHS_Warehouse", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_POSItems_Denied", "Cat_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropIndex("dbo.Tb_POSItems_Denied", new[] { "Cat_WarehouseId_FK" });
            DropColumn("dbo.Tb_POSItems_Denied", "Cat_WarehouseId_FK");
        }
    }
}
