namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_DaysToPayOffTheDebt : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "DaysToPayOffTheDebt", c => c.Int(nullable: false,defaultValue:5));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "DaysToPayOffTheDebt");
        }
    }
}
