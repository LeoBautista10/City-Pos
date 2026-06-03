namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MaxArticleWarehouseItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_WarehouseItem", "MaxArticle", c => c.Decimal(nullable: false, precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_WHS_WarehouseItem", "MaxArticle");
        }
    }
}
