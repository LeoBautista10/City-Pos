namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_manifiesto_return : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PiL_PickingListItemManifesto", "AmountReturned", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_PiL_PickingListItemManifesto", "GrossWeight", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_PiL_PickingListItemManifesto", "NetWeight", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_PiL_PickingListItemManifesto", "PalletWeight", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_PiL_PickingListItemManifesto", "BoxAverangeWeight", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_PiL_PickingListItemManifesto", "BoxAverangeWeight", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_PiL_PickingListItemManifesto", "PalletWeight", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_PiL_PickingListItemManifesto", "NetWeight", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_PiL_PickingListItemManifesto", "GrossWeight", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            DropColumn("dbo.Tb_PiL_PickingListItemManifesto", "AmountReturned");
        }
    }
}
