namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_bit_PreInventorySchedule : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_PreInventory_Schedule", "Active", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_PreInventory_Schedule", "Active");
        }
    }
}
