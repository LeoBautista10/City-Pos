namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_AddColumn_ImmediateTaxCancellation_tb_Company_tbInvoice : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_Invoice", "ImmediateTaxCancellation", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "ImmediateTaxCancellation", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "ImmediateTaxCancellation");
            DropColumn("dbo.Tb_CFDI_Invoice", "ImmediateTaxCancellation");
        }
    }
}
