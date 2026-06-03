namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_ProfitSplitAdjustment : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "ProfitSplitAdjustment", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "Persentage_ProfitSplitAdjustment", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "Persentage_ProfitSplitAdjustment");
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "ProfitSplitAdjustment");
        }
    }
}
