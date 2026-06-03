namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_PallerInDataLabelPicking : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PiL_PickingItem_DataLabel", "Pallet", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PiL_PickingItem_DataLabel", "Pallet");
        }
    }
}
