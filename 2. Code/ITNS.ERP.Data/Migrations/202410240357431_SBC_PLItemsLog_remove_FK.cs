namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PLItemsLog_remove_FK : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cat_PriceListItemsLog", "PriceListItemId_FK", "dbo.Tb_Cat_PriceListItems");
            DropIndex("dbo.Tb_Cat_PriceListItemsLog", new[] { "PriceListItemId_FK" });
            DropColumn("dbo.Tb_Cat_PriceListItemsLog", "PriceListItemId_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_PriceListItemsLog", "PriceListItemId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cat_PriceListItemsLog", "PriceListItemId_FK");
            AddForeignKey("dbo.Tb_Cat_PriceListItemsLog", "PriceListItemId_FK", "dbo.Tb_Cat_PriceListItems", "Id");
        }
    }
}
