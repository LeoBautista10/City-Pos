namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_POSconfig_bits : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "IsBranchBlocked", c => c.Boolean(nullable: false,defaultValue:false));
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "DayBlocked", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "DayBlocked");
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "IsBranchBlocked");
        }
    }
}
