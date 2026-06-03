namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ArticleTaxes : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_ArticleTaxes",
                c => new
                    {
                        Cat_ArticleId_FK = c.Int(nullable: false),
                        Cat_ValueTaxesId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => new { t.Cat_ArticleId_FK, t.Cat_ValueTaxesId_FK })
                .ForeignKey("dbo.Tb_Cat_Article", t => t.Cat_ArticleId_FK)
                .ForeignKey("dbo.Tb_Cat_ValueTaxes", t => t.Cat_ValueTaxesId_FK)
                .Index(t => t.Cat_ArticleId_FK)
                .Index(t => t.Cat_ValueTaxesId_FK);
            
            AddColumn("dbo.Tb_Cat_ValueTaxes", "Percentage", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_ArticleTaxes", "Cat_ValueTaxesId_FK", "dbo.Tb_Cat_ValueTaxes");
            DropForeignKey("dbo.Tb_Cat_ArticleTaxes", "Cat_ArticleId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_Cat_ArticleTaxes", new[] { "Cat_ValueTaxesId_FK" });
            DropIndex("dbo.Tb_Cat_ArticleTaxes", new[] { "Cat_ArticleId_FK" });
            DropColumn("dbo.Tb_Cat_ValueTaxes", "Percentage");
            DropTable("dbo.Tb_Cat_ArticleTaxes");
        }
    }
}
