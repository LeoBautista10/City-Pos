namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CfdiItems_Fk_posItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_InvoiceItem", "SA_POSItemId_FK", c => c.Int());
            CreateIndex("dbo.Tb_CFDI_InvoiceItem", "SA_POSItemId_FK");
            AddForeignKey("dbo.Tb_CFDI_InvoiceItem", "SA_POSItemId_FK", "dbo.Tb_SA_POSItems", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_CFDI_InvoiceItem", "SA_POSItemId_FK", "dbo.Tb_SA_POSItems");
            DropIndex("dbo.Tb_CFDI_InvoiceItem", new[] { "SA_POSItemId_FK" });
            DropColumn("dbo.Tb_CFDI_InvoiceItem", "SA_POSItemId_FK");
        }
    }
}
