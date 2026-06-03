namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_CAT_ITEM_OPTIONAL : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleInsurance", "Cat_ItemId_FK", "dbo.Tb_Cat_Article");
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleInsurance", "RetailTypeSaleId_FK", "dbo.Tb_Cat_RetailTypeSale");
            DropIndex("dbo.Tb_Cat_RetailTypeSaleInsurance", new[] { "RetailTypeSaleId_FK", "Cat_ItemId_FK" });
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "Cat_ArticleId_Insurance", c => c.Int());
            CreateIndex("dbo.Tb_Cat_RetailTypeSale", "Cat_ArticleId_Insurance");
            AddForeignKey("dbo.Tb_Cat_RetailTypeSale", "Cat_ArticleId_Insurance", "dbo.Tb_Cat_Article", "Id");
            DropTable("dbo.Tb_Cat_RetailTypeSaleInsurance");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Tb_Cat_RetailTypeSaleInsurance",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RetailTypeSaleId_FK = c.Int(nullable: false),
                        Cat_ItemId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            DropForeignKey("dbo.Tb_Cat_RetailTypeSale", "Cat_ArticleId_Insurance", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_Cat_RetailTypeSale", new[] { "Cat_ArticleId_Insurance" });
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "Cat_ArticleId_Insurance");
            CreateIndex("dbo.Tb_Cat_RetailTypeSaleInsurance", new[] { "RetailTypeSaleId_FK", "Cat_ItemId_FK" }, unique: true);
            AddForeignKey("dbo.Tb_Cat_RetailTypeSaleInsurance", "RetailTypeSaleId_FK", "dbo.Tb_Cat_RetailTypeSale", "Id");
            AddForeignKey("dbo.Tb_Cat_RetailTypeSaleInsurance", "Cat_ItemId_FK", "dbo.Tb_Cat_Article", "Id");
        }
    }
}
