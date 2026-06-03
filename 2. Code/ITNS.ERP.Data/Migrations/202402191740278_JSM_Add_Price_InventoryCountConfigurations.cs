namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_Price_InventoryCountConfigurations : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Inv_InventoryCount", "Price", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Inv_InventoryCount", "Price");
        }
    }
}
