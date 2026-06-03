namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_sale_invoice_to_add_TaxRegime : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_Sale_InvoiceTo", "Street", c => c.String(maxLength: 250));
            AddColumn("dbo.Tb_SA_Sale_InvoiceTo", "OutdoorNumber", c => c.String(maxLength: 250));
            AddColumn("dbo.Tb_SA_Sale_InvoiceTo", "Colony", c => c.String(maxLength: 250));
            AddColumn("dbo.Tb_SA_Sale_InvoiceTo", "ReferenceStreet", c => c.String(maxLength: 500));
            AddColumn("dbo.Tb_SA_Sale_InvoiceTo", "SAT_WayToPayId_FK", c => c.Int());
            AddColumn("dbo.Tb_SA_Sale_InvoiceTo", "SAT_TaxRegime_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_Sale_InvoiceTo", "SAT_WayToPayId_FK");
            CreateIndex("dbo.Tb_SA_Sale_InvoiceTo", "SAT_TaxRegime_FK");
            AddForeignKey("dbo.Tb_SA_Sale_InvoiceTo", "SAT_TaxRegime_FK", "dbo.Tb_Sys_SAT_TaxRegime", "Id");
            AddForeignKey("dbo.Tb_SA_Sale_InvoiceTo", "SAT_WayToPayId_FK", "dbo.Tb_Sys_SAT_WayToPay", "Id");
            DropColumn("dbo.Tb_SA_Sale_InvoiceTo", "Address1");
            DropColumn("dbo.Tb_SA_Sale_InvoiceTo", "Address2");
            DropColumn("dbo.Tb_SA_Sale_InvoiceTo", "Address3");
            DropColumn("dbo.Tb_SA_Sale_InvoiceTo", "Country");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_SA_Sale_InvoiceTo", "Country", c => c.String(maxLength: 30));
            AddColumn("dbo.Tb_SA_Sale_InvoiceTo", "Address3", c => c.String(maxLength: 250));
            AddColumn("dbo.Tb_SA_Sale_InvoiceTo", "Address2", c => c.String(maxLength: 250));
            AddColumn("dbo.Tb_SA_Sale_InvoiceTo", "Address1", c => c.String(maxLength: 250));
            DropForeignKey("dbo.Tb_SA_Sale_InvoiceTo", "SAT_WayToPayId_FK", "dbo.Tb_Sys_SAT_WayToPay");
            DropForeignKey("dbo.Tb_SA_Sale_InvoiceTo", "SAT_TaxRegime_FK", "dbo.Tb_Sys_SAT_TaxRegime");
            DropIndex("dbo.Tb_SA_Sale_InvoiceTo", new[] { "SAT_TaxRegime_FK" });
            DropIndex("dbo.Tb_SA_Sale_InvoiceTo", new[] { "SAT_WayToPayId_FK" });
            DropColumn("dbo.Tb_SA_Sale_InvoiceTo", "SAT_TaxRegime_FK");
            DropColumn("dbo.Tb_SA_Sale_InvoiceTo", "SAT_WayToPayId_FK");
            DropColumn("dbo.Tb_SA_Sale_InvoiceTo", "ReferenceStreet");
            DropColumn("dbo.Tb_SA_Sale_InvoiceTo", "Colony");
            DropColumn("dbo.Tb_SA_Sale_InvoiceTo", "OutdoorNumber");
            DropColumn("dbo.Tb_SA_Sale_InvoiceTo", "Street");
        }
    }
}
