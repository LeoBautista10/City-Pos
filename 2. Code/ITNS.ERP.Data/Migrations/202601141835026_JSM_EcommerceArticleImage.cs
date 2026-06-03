namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_EcommerceArticleImage : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Ecommerce_Cat_Article_Images",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ecommerce_Cat_ArticleId_FK = c.Int(nullable: false),
                        NameFile = c.String(nullable: false, maxLength: 250),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Ecommerce_Cat_Article", t => t.Ecommerce_Cat_ArticleId_FK)
                .Index(t => t.Ecommerce_Cat_ArticleId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Article_Images", "Ecommerce_Cat_ArticleId_FK", "dbo.Tb_Ecommerce_Cat_Article");
            DropIndex("dbo.Tb_Ecommerce_Cat_Article_Images", new[] { "Ecommerce_Cat_ArticleId_FK" });
            DropTable("dbo.Tb_Ecommerce_Cat_Article_Images");
        }
    }
}
