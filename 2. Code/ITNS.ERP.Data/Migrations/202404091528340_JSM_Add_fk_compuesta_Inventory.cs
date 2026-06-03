namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_fk_compuesta_Inventory : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Inv_Inventory", new[] { "WHS_WarehouseId_FK", "Folio" });
            DropIndex("dbo.Tb_Inv_Inventory", new[] { "Sys_TypeInventoryId_FK" });
            CreateIndex("dbo.Tb_Inv_Inventory", new[] { "WHS_WarehouseId_FK", "Folio", "Sys_TypeInventoryId_FK" }, unique: true);
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Inv_Inventory", new[] { "WHS_WarehouseId_FK", "Folio", "Sys_TypeInventoryId_FK" });
            CreateIndex("dbo.Tb_Inv_Inventory", "Sys_TypeInventoryId_FK");
            CreateIndex("dbo.Tb_Inv_Inventory", new[] { "WHS_WarehouseId_FK", "Folio" }, unique: true);
        }
    }
}
