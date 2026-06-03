namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Discount_to_cfdi : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_Invoice", "DiscountRate", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_CFDI_Invoice", "DiscountAmount", c => c.Decimal(precision: 18, scale: 6));
            DropColumn("dbo.Tb_CFDI_Invoice", "Discount");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_CFDI_Invoice", "Discount", c => c.Decimal(precision: 18, scale: 6));
            DropColumn("dbo.Tb_CFDI_Invoice", "DiscountAmount");
            DropColumn("dbo.Tb_CFDI_Invoice", "DiscountRate");
        }
    }
}
