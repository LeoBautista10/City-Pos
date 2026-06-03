namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_POS_CouponsConfig : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "MaxCouponAmount", c => c.Decimal(nullable: false, precision: 18, scale: 2,defaultValue:0));
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "MaxCouponPercentage", c => c.Decimal(nullable: false, precision: 18, scale: 2,defaultValue:0));
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "SendTicket_WhatsApp", c => c.Boolean(nullable: false,defaultValue:false));
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "SendCupon_WhatsApp", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "SendCupon_WhatsApp");
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "SendTicket_WhatsApp");
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "MaxCouponPercentage");
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "MaxCouponAmount");
        }
    }
}
