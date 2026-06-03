namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_remove_columns_tb_RetailPaymentMethod : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Tb_Cat_RetailPaymentMethod", "Reference");
            DropColumn("dbo.Tb_Cat_RetailPaymentMethod", "Voucher");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_RetailPaymentMethod", "Voucher", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_RetailPaymentMethod", "Reference", c => c.String(maxLength: 120));
        }
    }
}
