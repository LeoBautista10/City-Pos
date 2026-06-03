namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Parameters_preinventory_POS_CONFIG : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "ClosingPreinventory", c => c.Boolean(nullable: false,defaultValue:false));
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "PercentagePreinventory", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "PercentagePreinventory");
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "ClosingPreinventory");
        }
    }
}
