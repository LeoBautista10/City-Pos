namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_SA_POSHitBalanceItems_ADD_POSFK_OPTIONAL : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSHitBalanceItems", "SA_POSId_FK", c => c.Int());
            AddColumn("dbo.Tb_SA_POSHitBalanceItems", "SA_POSItemId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_POSHitBalanceItems", "SA_POSId_FK");
            CreateIndex("dbo.Tb_SA_POSHitBalanceItems", "SA_POSItemId_FK");
            AddForeignKey("dbo.Tb_SA_POSHitBalanceItems", "SA_POSId_FK", "dbo.Tb_SA_POS", "Id");
            AddForeignKey("dbo.Tb_SA_POSHitBalanceItems", "SA_POSItemId_FK", "dbo.Tb_SA_POSItems", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POSHitBalanceItems", "SA_POSItemId_FK", "dbo.Tb_SA_POSItems");
            DropForeignKey("dbo.Tb_SA_POSHitBalanceItems", "SA_POSId_FK", "dbo.Tb_SA_POS");
            DropIndex("dbo.Tb_SA_POSHitBalanceItems", new[] { "SA_POSItemId_FK" });
            DropIndex("dbo.Tb_SA_POSHitBalanceItems", new[] { "SA_POSId_FK" });
            DropColumn("dbo.Tb_SA_POSHitBalanceItems", "SA_POSItemId_FK");
            DropColumn("dbo.Tb_SA_POSHitBalanceItems", "SA_POSId_FK");
        }
    }
}
