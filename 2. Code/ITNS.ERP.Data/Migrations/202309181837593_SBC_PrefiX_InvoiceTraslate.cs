namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PrefiX_InvoiceTraslate : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "PrefixInvoiceTraslate", c => c.String(nullable: false, maxLength: 3,defaultValue:"FTO" ));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "PrefixInvoiceTraslate");
        }
    }
}
