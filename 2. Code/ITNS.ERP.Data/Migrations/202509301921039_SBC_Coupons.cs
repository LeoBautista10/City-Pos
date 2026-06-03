namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Coupons : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_Coupons", "WHS_WarehouseId_FK", c => c.Int());
            AddColumn("dbo.Tb_SA_Coupons", "Percentage", c => c.Boolean(nullable: false));
            CreateIndex("dbo.Tb_SA_Coupons", "WHS_WarehouseId_FK");
            AddForeignKey("dbo.Tb_SA_Coupons", "WHS_WarehouseId_FK", "dbo.Tb_WHS_Warehouse", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_Coupons", "WHS_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropIndex("dbo.Tb_SA_Coupons", new[] { "WHS_WarehouseId_FK" });
            DropColumn("dbo.Tb_SA_Coupons", "Percentage");
            DropColumn("dbo.Tb_SA_Coupons", "WHS_WarehouseId_FK");
        }
    }
}
