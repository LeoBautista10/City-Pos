namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBCmanifiesto_returnKG : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PiL_PickingListItemManifesto", "LastKGReturned", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_PiL_PickingListItemManifesto", "AmountBoxesReturned", c => c.Int());
            DropColumn("dbo.Tb_PiL_PickingListItemManifesto", "AmountReturned");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_PiL_PickingListItemManifesto", "AmountReturned", c => c.Decimal(precision: 18, scale: 2));
            DropColumn("dbo.Tb_PiL_PickingListItemManifesto", "AmountBoxesReturned");
            DropColumn("dbo.Tb_PiL_PickingListItemManifesto", "LastKGReturned");
        }
    }
}
