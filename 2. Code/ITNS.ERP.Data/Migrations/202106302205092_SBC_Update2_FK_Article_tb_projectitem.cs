namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Update2_FK_Article_tb_projectitem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_Sale_ProjectConceptItem", "Cat_ArticleId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_Sale_ProjectConceptItem", "Cat_ArticleId_FK");
            AddForeignKey("dbo.Tb_SA_Sale_ProjectConceptItem", "Cat_ArticleId_FK", "dbo.Tb_Cat_Article", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_Sale_ProjectConceptItem", "Cat_ArticleId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_SA_Sale_ProjectConceptItem", new[] { "Cat_ArticleId_FK" });
            DropColumn("dbo.Tb_SA_Sale_ProjectConceptItem", "Cat_ArticleId_FK");
        }
    }
}
