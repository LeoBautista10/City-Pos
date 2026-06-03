namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PayJoyBalance_fk_warehouse : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSPayJoyBalanceItems", "WHS_BranchOfficeId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_POSPayJoyBalanceItems", "WHS_BranchOfficeId_FK");
            AddForeignKey("dbo.Tb_SA_POSPayJoyBalanceItems", "WHS_BranchOfficeId_FK", "dbo.Tb_WHS_Warehouse", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POSPayJoyBalanceItems", "WHS_BranchOfficeId_FK", "dbo.Tb_WHS_Warehouse");
            DropIndex("dbo.Tb_SA_POSPayJoyBalanceItems", new[] { "WHS_BranchOfficeId_FK" });
            DropColumn("dbo.Tb_SA_POSPayJoyBalanceItems", "WHS_BranchOfficeId_FK");
        }
    }
}
