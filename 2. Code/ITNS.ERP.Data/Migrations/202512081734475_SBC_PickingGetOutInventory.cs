namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PickingGetOutInventory : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PiL_PickingList", "ReservedItems", c => c.Boolean(nullable: false, defaultValue:true));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "PickingListTakesInventory", c => c.Boolean(nullable: false, defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "PickingListTakesInventory");
            DropColumn("dbo.Tb_PiL_PickingList", "ReservedItems");
        }
    }
}
