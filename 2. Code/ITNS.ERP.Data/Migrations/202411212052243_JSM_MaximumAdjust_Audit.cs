namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_MaximumAdjust_Audit : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "MaximumAdjust_Audit", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "MaximumAdjust_Audit");
        }
    }
}
