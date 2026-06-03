namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_WarehpuseHistorical : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_WHS_Warehouse_Historical", new[] { "WHS_WarehouseLotItemId_FK" });
            AddColumn("dbo.Tb_WHS_Warehouse_Historical", "WHS_WarehouseItemId_FK", c => c.Int());
            AlterColumn("dbo.Tb_WHS_Warehouse_Historical", "WHS_WarehouseLotItemId_FK", c => c.Int());
            CreateIndex("dbo.Tb_WHS_Warehouse_Historical", "WHS_WarehouseLotItemId_FK");
            CreateIndex("dbo.Tb_WHS_Warehouse_Historical", "WHS_WarehouseItemId_FK");
            CreateIndex("dbo.Tb_WHS_Warehouse_Historical", "OperationId");
            CreateIndex("dbo.Tb_WHS_Warehouse_Historical", "Folio");
            AddForeignKey("dbo.Tb_WHS_Warehouse_Historical", "WHS_WarehouseItemId_FK", "dbo.Tb_WHS_WarehouseItem", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_WHS_Warehouse_Historical", "WHS_WarehouseItemId_FK", "dbo.Tb_WHS_WarehouseItem");
            DropIndex("dbo.Tb_WHS_Warehouse_Historical", new[] { "Folio" });
            DropIndex("dbo.Tb_WHS_Warehouse_Historical", new[] { "OperationId" });
            DropIndex("dbo.Tb_WHS_Warehouse_Historical", new[] { "WHS_WarehouseItemId_FK" });
            DropIndex("dbo.Tb_WHS_Warehouse_Historical", new[] { "WHS_WarehouseLotItemId_FK" });
            AlterColumn("dbo.Tb_WHS_Warehouse_Historical", "WHS_WarehouseLotItemId_FK", c => c.Int(nullable: false));
            DropColumn("dbo.Tb_WHS_Warehouse_Historical", "WHS_WarehouseItemId_FK");
            CreateIndex("dbo.Tb_WHS_Warehouse_Historical", "WHS_WarehouseLotItemId_FK");
        }
    }
}
