namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Errors_InvoicePOS : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_WHS_Warehouse", "Sys_TypeTaxeId_Fk", "dbo.Tb_Sys_ItemTypeTaxes");
            DropIndex("dbo.Tb_WHS_Warehouse", new[] { "Sys_TypeTaxeId_Fk" });
            AddColumn("dbo.Tb_SA_POS", "ErrorInvoiced", c => c.Boolean());
            AddColumn("dbo.Tb_SA_POS", "ErrorInvoiceDescription", c => c.String());
            DropColumn("dbo.Tb_WHS_Warehouse", "Sys_TypeTaxeId_Fk");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_WHS_Warehouse", "Sys_TypeTaxeId_Fk", c => c.Int());
            DropColumn("dbo.Tb_SA_POS", "ErrorInvoiceDescription");
            DropColumn("dbo.Tb_SA_POS", "ErrorInvoiced");
            CreateIndex("dbo.Tb_WHS_Warehouse", "Sys_TypeTaxeId_Fk");
            AddForeignKey("dbo.Tb_WHS_Warehouse", "Sys_TypeTaxeId_Fk", "dbo.Tb_Sys_ItemTypeTaxes", "Id");
        }
    }
}
