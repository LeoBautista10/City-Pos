namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Add_tb_pil_pickinglist_column_ExitInventoryManual : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PiL_PickingList", "ExitInventoryManual", c => c.Boolean());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PiL_PickingList", "ExitInventoryManual");
        }
    }
}
