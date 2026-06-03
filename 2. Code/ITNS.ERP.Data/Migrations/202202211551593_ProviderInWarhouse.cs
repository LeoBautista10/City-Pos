namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProviderInWarhouse : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_Warehouse", "Cat_ProviderId_FK", c => c.Int());
            CreateIndex("dbo.Tb_LO_Logistic", "OR_WarehouseId_FK");
            CreateIndex("dbo.Tb_WHS_Warehouse", "Cat_ProviderId_FK");
            AddForeignKey("dbo.Tb_WHS_Warehouse", "Cat_ProviderId_FK", "dbo.Tb_Cat_Provider", "Id");
            AddForeignKey("dbo.Tb_LO_Logistic", "OR_WarehouseId_FK", "dbo.Tb_WHS_Warehouse", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_LO_Logistic", "OR_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_WHS_Warehouse", "Cat_ProviderId_FK", "dbo.Tb_Cat_Provider");
            DropIndex("dbo.Tb_WHS_Warehouse", new[] { "Cat_ProviderId_FK" });
            DropIndex("dbo.Tb_LO_Logistic", new[] { "OR_WarehouseId_FK" });
            DropColumn("dbo.Tb_WHS_Warehouse", "Cat_ProviderId_FK");
        }
    }
}
