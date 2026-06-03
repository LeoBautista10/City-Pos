namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PrecioListaLog : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_PriceListItemsLog", "Cat_ArticleId_FK", c => c.Int(nullable: false, defaultValue:53));
            AddColumn("dbo.Tb_Cat_PriceListItemsLog", "Cat_PriceListId_FK", c => c.Int(nullable: false, defaultValue: 1));
            CreateIndex("dbo.Tb_Cat_PriceListItemsLog", "Cat_ArticleId_FK");
            CreateIndex("dbo.Tb_Cat_PriceListItemsLog", "Cat_PriceListId_FK");
            AddForeignKey("dbo.Tb_Cat_PriceListItemsLog", "Cat_ArticleId_FK", "dbo.Tb_Cat_Article", "Id");
            AddForeignKey("dbo.Tb_Cat_PriceListItemsLog", "Cat_PriceListId_FK", "dbo.Tb_Cat_PriceList", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_PriceListItemsLog", "Cat_PriceListId_FK", "dbo.Tb_Cat_PriceList");
            DropForeignKey("dbo.Tb_Cat_PriceListItemsLog", "Cat_ArticleId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_Cat_PriceListItemsLog", new[] { "Cat_PriceListId_FK" });
            DropIndex("dbo.Tb_Cat_PriceListItemsLog", new[] { "Cat_ArticleId_FK" });
            DropColumn("dbo.Tb_Cat_PriceListItemsLog", "Cat_PriceListId_FK");
            DropColumn("dbo.Tb_Cat_PriceListItemsLog", "Cat_ArticleId_FK");
        }
    }
}
