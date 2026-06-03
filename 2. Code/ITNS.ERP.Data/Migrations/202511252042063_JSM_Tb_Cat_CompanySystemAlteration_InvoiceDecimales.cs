namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_Cat_CompanySystemAlteration_InvoiceDecimales : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "InvoiceDecimales", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "InvoiceDecimales");
        }
    }
}
