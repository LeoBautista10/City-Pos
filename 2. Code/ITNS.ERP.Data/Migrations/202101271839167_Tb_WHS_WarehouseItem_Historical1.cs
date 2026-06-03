namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Tb_WHS_WarehouseItem_Historical1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_WarehouseItem_Historical", "HistoricGeneral", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "HistoricGeneral", c => c.Boolean());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "HistoricGeneral");
            DropColumn("dbo.Tb_WHS_WarehouseItem_Historical", "HistoricGeneral");
        }
    }
}
