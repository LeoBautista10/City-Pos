namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class sbc_AddRetailCatalogs : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_RetailTypeSalePaymentMethods",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RetailTypeSaleId_FK = c.Int(nullable: false),
                        RetailPaymentMethodId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_RetailPaymentMethod", t => t.RetailPaymentMethodId_FK)
                .ForeignKey("dbo.Tb_Cat_RetailTypeSale", t => t.RetailTypeSaleId_FK)
                .Index(t => new { t.RetailTypeSaleId_FK, t.RetailPaymentMethodId_FK }, unique: true);
            
            CreateTable(
                "dbo.Tb_Cat_RetailTypeSaleSpecificItems",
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
            
            CreateTable(
                "dbo.Tb_Cat_RetailTypeSaleTypeItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RetailTypeSaleId_FK = c.Int(nullable: false),
                        RetailTypeItems = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_RetailTypeSale", t => t.RetailTypeSaleId_FK)
                .Index(t => new { t.RetailTypeSaleId_FK, t.RetailTypeItems }, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleTypeItems", "RetailTypeSaleId_FK", "dbo.Tb_Cat_RetailTypeSale");
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleSpecificItems", "RetailTypeSaleId_FK", "dbo.Tb_Cat_RetailTypeSale");
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleSpecificItems", "Cat_ItemId_FK", "dbo.Tb_Cat_Article");
            DropForeignKey("dbo.Tb_Cat_RetailTypeSalePaymentMethods", "RetailTypeSaleId_FK", "dbo.Tb_Cat_RetailTypeSale");
            DropForeignKey("dbo.Tb_Cat_RetailTypeSalePaymentMethods", "RetailPaymentMethodId_FK", "dbo.Tb_Cat_RetailPaymentMethod");
            DropIndex("dbo.Tb_Cat_RetailTypeSaleTypeItems", new[] { "RetailTypeSaleId_FK", "RetailTypeItems" });
            DropIndex("dbo.Tb_Cat_RetailTypeSaleSpecificItems", new[] { "RetailTypeSaleId_FK", "Cat_ItemId_FK" });
            DropIndex("dbo.Tb_Cat_RetailTypeSalePaymentMethods", new[] { "RetailTypeSaleId_FK", "RetailPaymentMethodId_FK" });
            DropTable("dbo.Tb_Cat_RetailTypeSaleTypeItems");
            DropTable("dbo.Tb_Cat_RetailTypeSaleSpecificItems");
            DropTable("dbo.Tb_Cat_RetailTypeSalePaymentMethods");
        }
    }
}
