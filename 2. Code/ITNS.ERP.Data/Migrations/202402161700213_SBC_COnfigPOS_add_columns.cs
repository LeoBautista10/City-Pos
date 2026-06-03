namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_COnfigPOS_add_columns : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "MaximumDaysSwapPayJoy", c => c.Int(nullable: false, defaultValue:5));
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "DownPaymentPercentage", c => c.Int(nullable: false, defaultValue:30));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "DownPaymentPercentage");
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "MaximumDaysSwapPayJoy");
        }
    }
}
