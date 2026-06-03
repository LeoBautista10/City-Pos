namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_ADD_bit_insurance_invoice_typesale : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "Invoice", c => c.Boolean(nullable: false,defaultValue:false));
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "insurance", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "insurance");
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "Invoice");
        }
    }
}
