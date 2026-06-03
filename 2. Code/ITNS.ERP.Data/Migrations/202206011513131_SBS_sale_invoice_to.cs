namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBS_sale_invoice_to : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_Sale_InvoiceTo",
                c => new
                    {
                        SA_SaleId_FK = c.Int(nullable: false),
                        RFC = c.String(maxLength: 15),
                        SAT_PaymentMethodId_FK = c.Int(),
                        SAT_UseCfdiId_FK = c.Int(),
                        LegalName = c.String(maxLength: 250),
                        Phone = c.String(maxLength: 35),
                        Address1 = c.String(maxLength: 250),
                        Address2 = c.String(maxLength: 250),
                        Address3 = c.String(maxLength: 250),
                        Address4 = c.String(maxLength: 250),
                        PostalCode = c.String(maxLength: 10),
                        City = c.String(maxLength: 50),
                        Cat_CityId_FK = c.Int(),
                        State = c.String(maxLength: 30),
                        Country = c.String(maxLength: 30),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.SA_SaleId_FK)
                .ForeignKey("dbo.Tb_Cat_City", t => t.Cat_CityId_FK)
                .ForeignKey("dbo.Tb_Sys_SAT_PaymentMethod", t => t.SAT_PaymentMethodId_FK)
                .ForeignKey("dbo.Tb_Sys_SAT_UseCFDI", t => t.SAT_UseCfdiId_FK)
                .ForeignKey("dbo.Tb_SA_Sale", t => t.SA_SaleId_FK)
                .Index(t => t.SA_SaleId_FK)
                .Index(t => t.SAT_PaymentMethodId_FK)
                .Index(t => t.SAT_UseCfdiId_FK)
                .Index(t => t.Cat_CityId_FK);
            
            AddColumn("dbo.Tb_Cat_CustomerShipTo", "CustomerEmailId", c => c.String());
            AddColumn("dbo.Tb_Cat_CustomerShipTo", "SellerCenterId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_CustomerShipTo", "SellerCenterId_FK");
            AddForeignKey("dbo.Tb_Cat_CustomerShipTo", "SellerCenterId_FK", "dbo.Tb_Cat_SellerCenters", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_Sale_InvoiceTo", "SA_SaleId_FK", "dbo.Tb_SA_Sale");
            DropForeignKey("dbo.Tb_SA_Sale_InvoiceTo", "SAT_UseCfdiId_FK", "dbo.Tb_Sys_SAT_UseCFDI");
            DropForeignKey("dbo.Tb_SA_Sale_InvoiceTo", "SAT_PaymentMethodId_FK", "dbo.Tb_Sys_SAT_PaymentMethod");
            DropForeignKey("dbo.Tb_SA_Sale_InvoiceTo", "Cat_CityId_FK", "dbo.Tb_Cat_City");
            DropForeignKey("dbo.Tb_Cat_CustomerShipTo", "SellerCenterId_FK", "dbo.Tb_Cat_SellerCenters");
            DropIndex("dbo.Tb_SA_Sale_InvoiceTo", new[] { "Cat_CityId_FK" });
            DropIndex("dbo.Tb_SA_Sale_InvoiceTo", new[] { "SAT_UseCfdiId_FK" });
            DropIndex("dbo.Tb_SA_Sale_InvoiceTo", new[] { "SAT_PaymentMethodId_FK" });
            DropIndex("dbo.Tb_SA_Sale_InvoiceTo", new[] { "SA_SaleId_FK" });
            DropIndex("dbo.Tb_Cat_CustomerShipTo", new[] { "SellerCenterId_FK" });
            DropColumn("dbo.Tb_Cat_CustomerShipTo", "SellerCenterId_FK");
            DropColumn("dbo.Tb_Cat_CustomerShipTo", "CustomerEmailId");
            DropTable("dbo.Tb_SA_Sale_InvoiceTo");
        }
    }
}
