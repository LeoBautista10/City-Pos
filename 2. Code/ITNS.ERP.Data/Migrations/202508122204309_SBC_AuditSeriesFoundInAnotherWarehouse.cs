namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_AuditSeriesFoundInAnotherWarehouse : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Inv_InventoryItem", "SeriesFoundInAnotherWarehouse", c => c.Boolean());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Inv_InventoryItem", "SeriesFoundInAnotherWarehouse");
        }
    }
}
