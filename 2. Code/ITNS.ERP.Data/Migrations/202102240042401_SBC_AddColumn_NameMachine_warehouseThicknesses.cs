namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_AddColumn_NameMachine_warehouseThicknesses : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_Warehouse_Thicknesses", "MachineName", c => c.String(maxLength: 50,defaultValue:"Mesa 1"));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_WHS_Warehouse_Thicknesses", "MachineName");
        }
    }
}
