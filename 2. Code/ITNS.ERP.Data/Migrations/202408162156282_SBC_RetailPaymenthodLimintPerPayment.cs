namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_RetailPaymenthodLimintPerPayment : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_RetailPaymentMethod", "LimitPerPayment", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_RetailPaymentMethod", "LimitPerPayment");
        }
    }
}
