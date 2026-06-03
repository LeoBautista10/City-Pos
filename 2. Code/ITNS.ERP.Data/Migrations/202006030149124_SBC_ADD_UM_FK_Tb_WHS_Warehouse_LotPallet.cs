namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_ADD_UM_FK_Tb_WHS_Warehouse_LotPallet : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Tb_WHS_Warehouse_LotPallet", "Cat_UnitOfMeasureId_FK");
            AddForeignKey("dbo.Tb_WHS_Warehouse_LotPallet", "Cat_UnitOfMeasureId_FK", "dbo.Tb_Cat_UnitOfMeasure", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_WHS_Warehouse_LotPallet", "Cat_UnitOfMeasureId_FK", "dbo.Tb_Cat_UnitOfMeasure");
            DropIndex("dbo.Tb_WHS_Warehouse_LotPallet", new[] { "Cat_UnitOfMeasureId_FK" });
        }
    }
}
