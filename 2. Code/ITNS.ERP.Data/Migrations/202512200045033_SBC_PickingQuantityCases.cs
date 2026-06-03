namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PickingQuantityCases : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PiL_PickingListItem", "QuantityCases", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PiL_PickingListItem", "QuantityCases");
        }
    }
}
