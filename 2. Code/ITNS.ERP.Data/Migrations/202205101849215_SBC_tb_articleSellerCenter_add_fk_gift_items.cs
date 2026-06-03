namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_tb_articleSellerCenter_add_fk_gift_items : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_ArticleSellerCenter", "Gift_ArticleId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_ArticleSellerCenter", "Gift_ArticleId_FK");
            AddForeignKey("dbo.Tb_Cat_ArticleSellerCenter", "Gift_ArticleId_FK", "dbo.Tb_Cat_Article", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_ArticleSellerCenter", "Gift_ArticleId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_Cat_ArticleSellerCenter", new[] { "Gift_ArticleId_FK" });
            DropColumn("dbo.Tb_Cat_ArticleSellerCenter", "Gift_ArticleId_FK");
        }
    }
}
