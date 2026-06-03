namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_Sv_Folios_Breathalyser_FK_lotItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Sv_Folios_Breathalyser", "WarehouseLotItemId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Sv_Folios_Breathalyser", "WarehouseLotItemId_FK");
            AddForeignKey("dbo.Tb_Sv_Folios_Breathalyser", "WarehouseLotItemId_FK", "dbo.Tb_WHS_Warehouse_LotItem", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sv_Folios_Breathalyser", "WarehouseLotItemId_FK", "dbo.Tb_WHS_Warehouse_LotItem");
            DropIndex("dbo.Tb_Sv_Folios_Breathalyser", new[] { "WarehouseLotItemId_FK" });
            DropColumn("dbo.Tb_Sv_Folios_Breathalyser", "WarehouseLotItemId_FK");
        }
    }
}
