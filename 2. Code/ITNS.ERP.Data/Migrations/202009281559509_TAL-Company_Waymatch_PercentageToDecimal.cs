namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TALCompany_Waymatch_PercentageToDecimal : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_CompanySystemAlteration", "Waymatch_Percentage", c => c.Decimal(nullable: false, precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_CompanySystemAlteration", "Waymatch_Percentage", c => c.Int(nullable: false));
        }
    }
}
