namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_add_column_Norma_DisposicionFiscal_tb_legend : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_LegendInvoice", "TaxProvision", c => c.String());
            AddColumn("dbo.Tb_Cat_LegendInvoice", "Rule", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_LegendInvoice", "Rule");
            DropColumn("dbo.Tb_Cat_LegendInvoice", "TaxProvision");
        }
    }
}
