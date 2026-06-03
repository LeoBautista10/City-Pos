namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_fields_Inventory : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Inv_Inventory", "PriceTotalOrginal", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_Inv_Inventory", "PriceTotalNew", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_Inv_Inventory", "MaximumAdjust_Audit", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Inv_Inventory", "MaximumAdjust_Audit");
            DropColumn("dbo.Tb_Inv_Inventory", "PriceTotalNew");
            DropColumn("dbo.Tb_Inv_Inventory", "PriceTotalOrginal");
        }
    }
}
