namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRSC_Tablas_Purchase_PurchaseItem : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_RQ_RequestQuotation_Purchase",
                c => new
                    {
                        RequestQuotationID_FK = c.Int(nullable: false),
                        Observation = c.String(nullable: false, maxLength: 250),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.RequestQuotationID_FK)
                .ForeignKey("dbo.Tb_RQ_RequestQuotation", t => t.RequestQuotationID_FK)
                .Index(t => t.RequestQuotationID_FK);
            
            CreateTable(
                "dbo.Tb_RQ_RequestQuotation_Purchase_Item",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RQ_RequestQuotationID_FK = c.Int(nullable: false),
                        RQ_MaterialID_FK = c.Int(nullable: false),
                        RQ_ProviderID_FK = c.Int(nullable: false),
                        CostFreeOnBoard = c.Decimal(precision: 18, scale: 2),
                        AmountQuoted = c.Decimal(precision: 18, scale: 2),
                        DeliveryTime = c.Int(),
                        SampleDeliveryTime = c.Int(),
                        CalculationOfMaterial = c.Decimal(precision: 18, scale: 2),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.RQ_MaterialID_FK)
                .ForeignKey("dbo.Tb_Cat_Provider", t => t.RQ_ProviderID_FK)
                .ForeignKey("dbo.Tb_RQ_RequestQuotation", t => t.RQ_RequestQuotationID_FK)
                .Index(t => t.RQ_RequestQuotationID_FK)
                .Index(t => t.RQ_MaterialID_FK)
                .Index(t => t.RQ_ProviderID_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_Purchase_Item", "RQ_RequestQuotationID_FK", "dbo.Tb_RQ_RequestQuotation");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_Purchase_Item", "RQ_ProviderID_FK", "dbo.Tb_Cat_Provider");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_Purchase_Item", "RQ_MaterialID_FK", "dbo.Tb_Cat_Article");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_Purchase", "RequestQuotationID_FK", "dbo.Tb_RQ_RequestQuotation");
            DropIndex("dbo.Tb_RQ_RequestQuotation_Purchase_Item", new[] { "RQ_ProviderID_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_Purchase_Item", new[] { "RQ_MaterialID_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_Purchase_Item", new[] { "RQ_RequestQuotationID_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_Purchase", new[] { "RequestQuotationID_FK" });
            DropTable("dbo.Tb_RQ_RequestQuotation_Purchase_Item");
            DropTable("dbo.Tb_RQ_RequestQuotation_Purchase");
        }
    }
}
