namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DeleteUniqueFK_Wfinancial : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_WHS_WarehouseFinancial", new[] { "WHS_WarehouseId_FK", "Cat_FinancialId_FK" });
            CreateIndex("dbo.Tb_WHS_WarehouseFinancial", "WHS_WarehouseId_FK");
            CreateIndex("dbo.Tb_WHS_WarehouseFinancial", "Cat_FinancialId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_WHS_WarehouseFinancial", new[] { "Cat_FinancialId_FK" });
            DropIndex("dbo.Tb_WHS_WarehouseFinancial", new[] { "WHS_WarehouseId_FK" });
            CreateIndex("dbo.Tb_WHS_WarehouseFinancial", new[] { "WHS_WarehouseId_FK", "Cat_FinancialId_FK" }, unique: true);
        }
    }
}
