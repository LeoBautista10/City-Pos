namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PJ_balance_Fk_PosItems_Fk_Item : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSPayJoyBalanceItems", "SA_POSItemId_FK", c => c.Int());
            AddColumn("dbo.Tb_SA_POSPayJoyBalanceItems", "Cat_ItemId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_POSPayJoyBalanceItems", "SA_POSItemId_FK");
            CreateIndex("dbo.Tb_SA_POSPayJoyBalanceItems", "Cat_ItemId_FK");
            AddForeignKey("dbo.Tb_SA_POSPayJoyBalanceItems", "Cat_ItemId_FK", "dbo.Tb_Cat_Article", "Id");
            AddForeignKey("dbo.Tb_SA_POSPayJoyBalanceItems", "SA_POSItemId_FK", "dbo.Tb_SA_POSItems", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POSPayJoyBalanceItems", "SA_POSItemId_FK", "dbo.Tb_SA_POSItems");
            DropForeignKey("dbo.Tb_SA_POSPayJoyBalanceItems", "Cat_ItemId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_SA_POSPayJoyBalanceItems", new[] { "Cat_ItemId_FK" });
            DropIndex("dbo.Tb_SA_POSPayJoyBalanceItems", new[] { "SA_POSItemId_FK" });
            DropColumn("dbo.Tb_SA_POSPayJoyBalanceItems", "Cat_ItemId_FK");
            DropColumn("dbo.Tb_SA_POSPayJoyBalanceItems", "SA_POSItemId_FK");
        }
    }
}
