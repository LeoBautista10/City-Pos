namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_warehouse_longitud_latitud : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_Warehouse", "Longitud", c => c.String());
            AddColumn("dbo.Tb_WHS_Warehouse", "Latitud", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_WHS_Warehouse", "Latitud");
            DropColumn("dbo.Tb_WHS_Warehouse", "Longitud");
        }
    }
}
