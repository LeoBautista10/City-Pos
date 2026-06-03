namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class cambio_cantidad_decimales_pickingListItemProyecto : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_PiL_PickingListItem_ProjectGroupItem", "Quantity", c => c.Decimal(nullable: false, precision: 18, scale: 8));
            AlterColumn("dbo.Tb_PiL_PickingListItem_ProjectGroupItem", "CumulativeEstimate", c => c.Decimal(nullable: false, precision: 18, scale: 8));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_PiL_PickingListItem_ProjectGroupItem", "CumulativeEstimate", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_PiL_PickingListItem_ProjectGroupItem", "Quantity", c => c.Decimal(nullable: false, precision: 18, scale: 6));
        }
    }
}
