namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_fields_CompanyConfigPOS : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "TimePreInventory", c => c.String(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "InventoryDesviationPercentage", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "InventoryDesviationPercentage");
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "TimePreInventory");
        }
    }
}
