namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Ecommerce_Cat_Article_OriginalItemId : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Ecommerce_Cat_Article", "Cat_ArticleOriginalId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Ecommerce_Cat_Article", "Cat_ArticleOriginalId_FK");
            AddForeignKey("dbo.Tb_Ecommerce_Cat_Article", "Cat_ArticleOriginalId_FK", "dbo.Tb_Cat_Article", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Article", "Cat_ArticleOriginalId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_Ecommerce_Cat_Article", new[] { "Cat_ArticleOriginalId_FK" });
            DropColumn("dbo.Tb_Ecommerce_Cat_Article", "Cat_ArticleOriginalId_FK");
        }
    }
}
