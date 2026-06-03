namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Service_RestailtypeSale : DbMigration
    {
        public override void Up()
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
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.Cat_ItemId_FK)
                .ForeignKey("dbo.Tb_Cat_RetailTypeSale", t => t.RetailTypeSaleId_FK)
                .Index(t => new { t.RetailTypeSaleId_FK, t.Cat_ItemId_FK }, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleInsurance", "RetailTypeSaleId_FK", "dbo.Tb_Cat_RetailTypeSale");
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleInsurance", "Cat_ItemId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_Cat_RetailTypeSaleInsurance", new[] { "RetailTypeSaleId_FK", "Cat_ItemId_FK" });
            DropTable("dbo.Tb_Cat_RetailTypeSaleInsurance");
        }
    }
}
