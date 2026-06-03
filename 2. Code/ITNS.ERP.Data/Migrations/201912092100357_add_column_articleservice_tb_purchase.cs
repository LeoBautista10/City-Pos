namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class add_column_articleservice_tb_purchase : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrder", "ArticleService", c => c.Boolean(nullable: false,defaultValue:true));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PO_PurchaseOrder", "ArticleService");
        }
    }
}
