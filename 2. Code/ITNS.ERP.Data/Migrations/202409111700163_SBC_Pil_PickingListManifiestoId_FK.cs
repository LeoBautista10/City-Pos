namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Pil_PickingListManifiestoId_FK : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_PiL_PickingListItemLot", new[] { "Pil_PickingListItemId_FK" });
            AddColumn("dbo.Tb_PiL_PickingListItemLot", "Pil_PickingListManifiestoId_FK", c => c.Int());
            AlterColumn("dbo.Tb_PiL_PickingListItemLot", "Pil_PickingListItemId_FK", c => c.Int());
            CreateIndex("dbo.Tb_PiL_PickingListItemLot", "Pil_PickingListItemId_FK");
            CreateIndex("dbo.Tb_PiL_PickingListItemLot", "Pil_PickingListManifiestoId_FK");
            AddForeignKey("dbo.Tb_PiL_PickingListItemLot", "Pil_PickingListManifiestoId_FK", "dbo.Tb_PiL_PickingListItemManifesto", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PiL_PickingListItemLot", "Pil_PickingListManifiestoId_FK", "dbo.Tb_PiL_PickingListItemManifesto");
            DropIndex("dbo.Tb_PiL_PickingListItemLot", new[] { "Pil_PickingListManifiestoId_FK" });
            DropIndex("dbo.Tb_PiL_PickingListItemLot", new[] { "Pil_PickingListItemId_FK" });
            AlterColumn("dbo.Tb_PiL_PickingListItemLot", "Pil_PickingListItemId_FK", c => c.Int(nullable: false));
            DropColumn("dbo.Tb_PiL_PickingListItemLot", "Pil_PickingListManifiestoId_FK");
            CreateIndex("dbo.Tb_PiL_PickingListItemLot", "Pil_PickingListItemId_FK");
        }
    }
}
