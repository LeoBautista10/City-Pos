namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Ecommerce_Article_Classification : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Ecommerce_Article_Classification1",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ecommerce_Cat_ArticleId_FK = c.Int(nullable: false),
                        Cat_ArticleId_FK = c.Int(nullable: false),
                        Cat_Classification_1Id_FK = c.Int(nullable: false),
                        Existence = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.Cat_ArticleId_FK)
                .ForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_1", t => t.Cat_Classification_1Id_FK)
                .ForeignKey("dbo.Tb_Ecommerce_Cat_Article", t => t.Ecommerce_Cat_ArticleId_FK)
                .Index(t => new { t.Ecommerce_Cat_ArticleId_FK, t.Cat_ArticleId_FK, t.Cat_Classification_1Id_FK }, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Ecommerce_Article_Classification1", "Ecommerce_Cat_ArticleId_FK", "dbo.Tb_Ecommerce_Cat_Article");
            DropForeignKey("dbo.Tb_Ecommerce_Article_Classification1", "Cat_Classification_1Id_FK", "dbo.Tb_Ecommerce_Cat_Art_Classification_1");
            DropForeignKey("dbo.Tb_Ecommerce_Article_Classification1", "Cat_ArticleId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_Ecommerce_Article_Classification1", new[] { "Ecommerce_Cat_ArticleId_FK", "Cat_ArticleId_FK", "Cat_Classification_1Id_FK" });
            DropTable("dbo.Tb_Ecommerce_Article_Classification1");
        }
    }
}
