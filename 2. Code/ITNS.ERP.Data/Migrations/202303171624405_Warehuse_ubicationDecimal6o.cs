namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Warehuse_ubicationDecimal6o : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_WHS_Warehouse_Ubication", "Volume", c => c.Decimal(nullable: false, precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_WHS_Warehouse_Ubication", "Volume", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
    }
}
