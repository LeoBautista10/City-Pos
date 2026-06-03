namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_EcommerceArticleImage_OriginalArticleId : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Ecommerce_Cat_Article_Images", "Cat_ArticleOreiginalId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Ecommerce_Cat_Article_Images", "Cat_ArticleOreiginalId_FK");
            AddForeignKey("dbo.Tb_Ecommerce_Cat_Article_Images", "Cat_ArticleOreiginalId_FK", "dbo.Tb_Cat_Article", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Article_Images", "Cat_ArticleOreiginalId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_Ecommerce_Cat_Article_Images", new[] { "Cat_ArticleOreiginalId_FK" });
            DropColumn("dbo.Tb_Ecommerce_Cat_Article_Images", "Cat_ArticleOreiginalId_FK");
        }
    }
}
