namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_histico_movements_reservation_folio_string : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_WHS_WarehouseReserved_Historical", "Folio", c => c.String(nullable: false, maxLength: 20));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_WHS_WarehouseReserved_Historical", "Folio", c => c.Int(nullable: false));
        }
    }
}
