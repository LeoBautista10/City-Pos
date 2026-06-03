namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_add_tb_SummaryClosedCOntract : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PO_SummaryClosedContracts",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Utility_percentage = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Utility_Money = c.Decimal(nullable: false, precision: 18, scale: 6),
                        UtilityKG = c.Decimal(nullable: false, precision: 18, scale: 6),
                        ArticleId_FK = c.Int(nullable: false),
                        SaleQuantity = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Invoiced = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Charged = c.Decimal(nullable: false, precision: 18, scale: 6),
                        SA_Quantity = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Adjustment = c.Decimal(nullable: false, precision: 18, scale: 6),
                        RemainingInventory = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Income_SubtotalMXN = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Income_TaxMXN = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Income_TotalMXN = c.Decimal(nullable: false, precision: 18, scale: 6),
                        PurchaseOrderId_FK = c.Int(nullable: false),
                        PO_CurrencyId_FK = c.Int(nullable: false),
                        PO_ExchangeRate = c.Decimal(nullable: false, precision: 18, scale: 6),
                        PO_Quantity = c.Decimal(nullable: false, precision: 18, scale: 6),
                        PO_UnitMeasurementId_FK = c.Int(nullable: false),
                        PO_Total = c.Decimal(nullable: false, precision: 18, scale: 6),
                        PO_SubtotalMXN = c.Decimal(nullable: false, precision: 18, scale: 6),
                        PO_TaxMXN = c.Decimal(nullable: false, precision: 18, scale: 6),
                        PO_TotalMXN = c.Decimal(nullable: false, precision: 18, scale: 6),
                        OE_SubtotalMXN = c.Decimal(nullable: false, precision: 18, scale: 6),
                        OE_TaxMXN = c.Decimal(nullable: false, precision: 18, scale: 6),
                        OE_TotalMXN = c.Decimal(nullable: false, precision: 18, scale: 6),
                        MI_SubtotalMXN = c.Decimal(nullable: false, precision: 18, scale: 6),
                        MI_TaxMXN = c.Decimal(nullable: false, precision: 18, scale: 6),
                        MI_TotalMXN = c.Decimal(nullable: false, precision: 18, scale: 6),
                        FC_SubtotalMXN = c.Decimal(nullable: false, precision: 18, scale: 6),
                        FC_TaxMXN = c.Decimal(nullable: false, precision: 18, scale: 6),
                        FC_TotalMXN = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.ArticleId_FK)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Cat_Currency", t => t.PO_CurrencyId_FK)
                .ForeignKey("dbo.Tb_PO_PurchaseOrder", t => t.PurchaseOrderId_FK)
                .ForeignKey("dbo.Tb_Cat_UnitOfMeasureConversion", t => t.PO_UnitMeasurementId_FK)
                .Index(t => t.Cat_CompanyId_FK)
                .Index(t => t.ArticleId_FK)
                .Index(t => t.PurchaseOrderId_FK)
                .Index(t => t.PO_CurrencyId_FK)
                .Index(t => t.PO_UnitMeasurementId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PO_SummaryClosedContracts", "PO_UnitMeasurementId_FK", "dbo.Tb_Cat_UnitOfMeasureConversion");
            DropForeignKey("dbo.Tb_PO_SummaryClosedContracts", "PurchaseOrderId_FK", "dbo.Tb_PO_PurchaseOrder");
            DropForeignKey("dbo.Tb_PO_SummaryClosedContracts", "PO_CurrencyId_FK", "dbo.Tb_Cat_Currency");
            DropForeignKey("dbo.Tb_PO_SummaryClosedContracts", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_PO_SummaryClosedContracts", "ArticleId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_PO_SummaryClosedContracts", new[] { "PO_UnitMeasurementId_FK" });
            DropIndex("dbo.Tb_PO_SummaryClosedContracts", new[] { "PO_CurrencyId_FK" });
            DropIndex("dbo.Tb_PO_SummaryClosedContracts", new[] { "PurchaseOrderId_FK" });
            DropIndex("dbo.Tb_PO_SummaryClosedContracts", new[] { "ArticleId_FK" });
            DropIndex("dbo.Tb_PO_SummaryClosedContracts", new[] { "Cat_CompanyId_FK" });
            DropTable("dbo.Tb_PO_SummaryClosedContracts");
        }
    }
}
