namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PickingList_AutomaticInvoiced : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PiL_PickingList", "AutomaticInvoiced", c => c.Boolean(nullable: false, defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PiL_PickingList", "AutomaticInvoiced");
        }
    }
}
