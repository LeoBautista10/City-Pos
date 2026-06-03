namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Invoice_FK_Warehouse : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_Invoice", "WHS_WarehouseId_FK", c => c.Int());
            CreateIndex("dbo.Tb_CFDI_Invoice", "WHS_WarehouseId_FK");
            AddForeignKey("dbo.Tb_CFDI_Invoice", "WHS_WarehouseId_FK", "dbo.Tb_WHS_Warehouse", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_CFDI_Invoice", "WHS_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropIndex("dbo.Tb_CFDI_Invoice", new[] { "WHS_WarehouseId_FK" });
            DropColumn("dbo.Tb_CFDI_Invoice", "WHS_WarehouseId_FK");
        }
    }
}
