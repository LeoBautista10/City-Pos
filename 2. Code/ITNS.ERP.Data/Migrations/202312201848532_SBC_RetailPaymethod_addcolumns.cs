namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_RetailPaymethod_addcolumns : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_RetailPaymentMethod", "RequireReference", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_RetailPaymentMethod", "Reference", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_Cat_RetailPaymentMethod", "RequireVoucher", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_RetailPaymentMethod", "Voucher", c => c.String(maxLength: 300));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_RetailPaymentMethod", "Voucher");
            DropColumn("dbo.Tb_Cat_RetailPaymentMethod", "RequireVoucher");
            DropColumn("dbo.Tb_Cat_RetailPaymentMethod", "Reference");
            DropColumn("dbo.Tb_Cat_RetailPaymentMethod", "RequireReference");
        }
    }
}
