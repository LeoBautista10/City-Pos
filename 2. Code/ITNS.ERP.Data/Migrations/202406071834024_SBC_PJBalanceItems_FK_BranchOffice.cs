namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PJBalanceItems_FK_BranchOffice : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSPayJoyBalanceItems", "DeviceFoundIn_WHS_BranchId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_POSPayJoyBalanceItems", "DeviceFoundIn_WHS_BranchId_FK");
            AddForeignKey("dbo.Tb_SA_POSPayJoyBalanceItems", "DeviceFoundIn_WHS_BranchId_FK", "dbo.Tb_WHS_Warehouse", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POSPayJoyBalanceItems", "DeviceFoundIn_WHS_BranchId_FK", "dbo.Tb_WHS_Warehouse");
            DropIndex("dbo.Tb_SA_POSPayJoyBalanceItems", new[] { "DeviceFoundIn_WHS_BranchId_FK" });
            DropColumn("dbo.Tb_SA_POSPayJoyBalanceItems", "DeviceFoundIn_WHS_BranchId_FK");
        }
    }
}
