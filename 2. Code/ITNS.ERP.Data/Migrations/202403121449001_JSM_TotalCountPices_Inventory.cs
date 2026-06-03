namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_TotalCountPices_Inventory : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Inv_InventoryDifference", "TotalCountPices", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Inv_InventoryDifference", "TotalCountPices");
        }
    }
}
