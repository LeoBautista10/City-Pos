namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ArticleComponent : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_ArticleComponent",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Parent_ArticleId_FK = c.Int(nullable: false),
                        Soon_ArticleId_FK = c.Int(nullable: false),
                        Price = c.Decimal(precision: 18, scale: 6),
                        Quantity = c.Decimal(precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.Parent_ArticleId_FK)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.Soon_ArticleId_FK)
                .Index(t => t.Parent_ArticleId_FK)
                .Index(t => t.Soon_ArticleId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_ArticleComponent", "Soon_ArticleId_FK", "dbo.Tb_Cat_Article");
            DropForeignKey("dbo.Tb_Cat_ArticleComponent", "Parent_ArticleId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_Cat_ArticleComponent", new[] { "Soon_ArticleId_FK" });
            DropIndex("dbo.Tb_Cat_ArticleComponent", new[] { "Parent_ArticleId_FK" });
            DropTable("dbo.Tb_Cat_ArticleComponent");
        }
    }
}
