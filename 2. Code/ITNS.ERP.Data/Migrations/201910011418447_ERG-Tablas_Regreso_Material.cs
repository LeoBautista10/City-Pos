namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGTablas_Regreso_Material : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Tb_Cat_TypeTransaction", newName: "Tb_Sys_TypeTransaction");
            CreateTable(
                "dbo.Tb_PP_Invoice_ReturnItemLot",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PP_Invoice_ReturnItemId_FK = c.Int(nullable: false),
                        WHS_WarehouseLotItemId_FK = c.Int(nullable: false),
                        Quantity = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_PP_Invoice_ReturnItem", t => t.PP_Invoice_ReturnItemId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse_LotItem", t => t.WHS_WarehouseLotItemId_FK)
                .Index(t => t.PP_Invoice_ReturnItemId_FK)
                .Index(t => t.WHS_WarehouseLotItemId_FK);
            
            CreateTable(
                "dbo.Tb_PP_Invoice_ReturnItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PP_Invoice_ReturnId_FK = c.Int(nullable: false),
                        Cat_ArticleId_FK = c.Int(nullable: false),
                        UnitCost = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Quantity = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Received = c.Decimal(nullable: false, precision: 18, scale: 6),
                        ToReturn = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.Cat_ArticleId_FK)
                .ForeignKey("dbo.Tb_PP_Invoice_Return", t => t.PP_Invoice_ReturnId_FK)
                .Index(t => t.PP_Invoice_ReturnId_FK)
                .Index(t => t.Cat_ArticleId_FK);
            
            CreateTable(
                "dbo.Tb_PP_Invoice_Return",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        PP_InvoiceId_FK = c.Int(nullable: false),
                        Folio = c.Int(nullable: false),
                        Status = c.Boolean(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_PP_Invoice", t => t.PP_InvoiceId_FK)
                .Index(t => new { t.Cat_CompanyId_FK, t.Folio }, unique: true)
                .Index(t => t.PP_InvoiceId_FK);
            
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "ReturnCreditNote", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "PrefixReturnCreditNote", c => c.String());
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PP_Invoice_ReturnItemLot", "WHS_WarehouseLotItemId_FK", "dbo.Tb_WHS_Warehouse_LotItem");
            DropForeignKey("dbo.Tb_PP_Invoice_ReturnItemLot", "PP_Invoice_ReturnItemId_FK", "dbo.Tb_PP_Invoice_ReturnItem");
            DropForeignKey("dbo.Tb_PP_Invoice_ReturnItem", "PP_Invoice_ReturnId_FK", "dbo.Tb_PP_Invoice_Return");
            DropForeignKey("dbo.Tb_PP_Invoice_Return", "PP_InvoiceId_FK", "dbo.Tb_PP_Invoice");
            DropForeignKey("dbo.Tb_PP_Invoice_Return", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_PP_Invoice_ReturnItem", "Cat_ArticleId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_PP_Invoice_Return", new[] { "PP_InvoiceId_FK" });
            DropIndex("dbo.Tb_PP_Invoice_Return", new[] { "Cat_CompanyId_FK", "Folio" });
            DropIndex("dbo.Tb_PP_Invoice_ReturnItem", new[] { "Cat_ArticleId_FK" });
            DropIndex("dbo.Tb_PP_Invoice_ReturnItem", new[] { "PP_Invoice_ReturnId_FK" });
            DropIndex("dbo.Tb_PP_Invoice_ReturnItemLot", new[] { "WHS_WarehouseLotItemId_FK" });
            DropIndex("dbo.Tb_PP_Invoice_ReturnItemLot", new[] { "PP_Invoice_ReturnItemId_FK" });
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "PrefixReturnCreditNote");
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "ReturnCreditNote");
            DropTable("dbo.Tb_PP_Invoice_Return");
            DropTable("dbo.Tb_PP_Invoice_ReturnItem");
            DropTable("dbo.Tb_PP_Invoice_ReturnItemLot");
            RenameTable(name: "dbo.Tb_Sys_TypeTransaction", newName: "Tb_Cat_TypeTransaction");
        }
    }
}
