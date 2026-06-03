namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERPConsolidado_Por_Articulo : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_Warehouse_Consolidated", "Cat_ArticleId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_WHS_Warehouse_Consolidated", "Cat_ArticleId_FK");
            AddForeignKey("dbo.Tb_WHS_Warehouse_Consolidated", "Cat_ArticleId_FK", "dbo.Tb_Cat_Article", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_WHS_Warehouse_Consolidated", "Cat_ArticleId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_WHS_Warehouse_Consolidated", new[] { "Cat_ArticleId_FK" });
            DropColumn("dbo.Tb_WHS_Warehouse_Consolidated", "Cat_ArticleId_FK");
        }
    }
}
