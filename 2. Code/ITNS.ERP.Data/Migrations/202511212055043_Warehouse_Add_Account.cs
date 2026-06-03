namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Warehouse_Add_Account : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_Warehouse", "Cat_AccountSaleId_FK", c => c.Int());
            AddColumn("dbo.Tb_WHS_Warehouse", "Cat_AccountCustomerId_FK", c => c.Int());
            CreateIndex("dbo.Tb_WHS_Warehouse", "Cat_AccountSaleId_FK");
            CreateIndex("dbo.Tb_WHS_Warehouse", "Cat_AccountCustomerId_FK");
            AddForeignKey("dbo.Tb_WHS_Warehouse", "Cat_AccountCustomerId_FK", "dbo.Tb_Cat_Account", "Id");
            AddForeignKey("dbo.Tb_WHS_Warehouse", "Cat_AccountSaleId_FK", "dbo.Tb_Cat_Account", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_WHS_Warehouse", "Cat_AccountSaleId_FK", "dbo.Tb_Cat_Account");
            DropForeignKey("dbo.Tb_WHS_Warehouse", "Cat_AccountCustomerId_FK", "dbo.Tb_Cat_Account");
            DropIndex("dbo.Tb_WHS_Warehouse", new[] { "Cat_AccountCustomerId_FK" });
            DropIndex("dbo.Tb_WHS_Warehouse", new[] { "Cat_AccountSaleId_FK" });
            DropColumn("dbo.Tb_WHS_Warehouse", "Cat_AccountCustomerId_FK");
            DropColumn("dbo.Tb_WHS_Warehouse", "Cat_AccountSaleId_FK");
        }
    }
}
