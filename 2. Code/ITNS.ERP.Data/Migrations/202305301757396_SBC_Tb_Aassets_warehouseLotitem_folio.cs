namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_Aassets_warehouseLotitem_folio : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Assets", "Warehouse_LotItem_Folio", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Assets", "Warehouse_LotItem_Folio");
        }
    }
}
