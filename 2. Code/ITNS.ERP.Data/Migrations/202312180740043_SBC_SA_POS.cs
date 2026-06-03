namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_SA_POS : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_POS",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Folio = c.Int(nullable: false),
                        RetailTypeSaleId_FK = c.Int(nullable: false),
                        Cat_BranchOfficeId_FK = c.Int(nullable: false),
                        Cat_CustomerId_FK = c.Int(nullable: false),
                        RequireInvoice = c.Boolean(nullable: false),
                        Invoiced = c.Boolean(),
                        Subtotal = c.Decimal(nullable: false, precision: 18, scale: 6),
                        WithheldTax = c.Decimal(precision: 18, scale: 6),
                        TransferTax = c.Decimal(precision: 18, scale: 6),
                        Discount = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Total = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Cat_Customer", t => t.Cat_CustomerId_FK)
                .ForeignKey("dbo.Tb_Cat_RetailTypeSale", t => t.RetailTypeSaleId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.Cat_BranchOfficeId_FK)
                .Index(t => new { t.Cat_CompanyId_FK, t.Folio })
                .Index(t => t.RetailTypeSaleId_FK)
                .Index(t => t.Cat_BranchOfficeId_FK)
                .Index(t => t.Cat_CustomerId_FK)
                .Index(t => t.Created_User);
            
            CreateTable(
                "dbo.Tb_SA_POSItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SA_POSId_FK = c.Int(nullable: false),
                        Cat_ItemId_FK = c.Int(nullable: false),
                        Amount = c.Int(nullable: false),
                        UnitPrice = c.Decimal(nullable: false, precision: 18, scale: 6),
                        SubTotal = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Discount = c.Decimal(nullable: false, precision: 18, scale: 6),
                        WithheldTax = c.Decimal(nullable: false, precision: 18, scale: 6),
                        TransferTax = c.Decimal(nullable: false, precision: 18, scale: 6),
                        PercentageTransferTax = c.Decimal(nullable: false, precision: 18, scale: 6),
                        PercentageWithheldTax = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Total = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.Cat_ItemId_FK)
                .ForeignKey("dbo.Tb_SA_POS", t => t.SA_POSId_FK)
                .Index(t => t.SA_POSId_FK)
                .Index(t => t.Cat_ItemId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POS", "Cat_BranchOfficeId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_SA_POS", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_SA_POSItems", "SA_POSId_FK", "dbo.Tb_SA_POS");
            DropForeignKey("dbo.Tb_SA_POSItems", "Cat_ItemId_FK", "dbo.Tb_Cat_Article");
            DropForeignKey("dbo.Tb_SA_POS", "RetailTypeSaleId_FK", "dbo.Tb_Cat_RetailTypeSale");
            DropForeignKey("dbo.Tb_SA_POS", "Cat_CustomerId_FK", "dbo.Tb_Cat_Customer");
            DropForeignKey("dbo.Tb_SA_POS", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_SA_POSItems", new[] { "Cat_ItemId_FK" });
            DropIndex("dbo.Tb_SA_POSItems", new[] { "SA_POSId_FK" });
            DropIndex("dbo.Tb_SA_POS", new[] { "Created_User" });
            DropIndex("dbo.Tb_SA_POS", new[] { "Cat_CustomerId_FK" });
            DropIndex("dbo.Tb_SA_POS", new[] { "Cat_BranchOfficeId_FK" });
            DropIndex("dbo.Tb_SA_POS", new[] { "RetailTypeSaleId_FK" });
            DropIndex("dbo.Tb_SA_POS", new[] { "Cat_CompanyId_FK", "Folio" });
            DropTable("dbo.Tb_SA_POSItems");
            DropTable("dbo.Tb_SA_POS");
        }
    }
}
