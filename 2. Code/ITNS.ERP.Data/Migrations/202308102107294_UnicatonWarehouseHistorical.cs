namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UnicatonWarehouseHistorical : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_Warehouse_Historical", "Ubication", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_WHS_Warehouse_Historical", "Ubication");
        }
    }
}
