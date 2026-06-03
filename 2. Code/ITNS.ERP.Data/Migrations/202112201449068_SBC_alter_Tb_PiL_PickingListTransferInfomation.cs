namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_alter_Tb_PiL_PickingListTransferInfomation : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "AutoTransporteId_FK" });
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "IdentificacionVehicularId_FK" });
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "SeguroId_FK" });
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "RemolqueId_Fk" });
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "TiposFiguraTransporteId_FK" });
            AlterColumn("dbo.Tb_PiL_PickingListTransferInformation", "AutoTransporteId_FK", c => c.Int());
            AlterColumn("dbo.Tb_PiL_PickingListTransferInformation", "IdentificacionVehicularId_FK", c => c.Int());
            AlterColumn("dbo.Tb_PiL_PickingListTransferInformation", "SeguroId_FK", c => c.Int());
            AlterColumn("dbo.Tb_PiL_PickingListTransferInformation", "RemolqueId_Fk", c => c.Int());
            AlterColumn("dbo.Tb_PiL_PickingListTransferInformation", "TiposFiguraTransporteId_FK", c => c.Int());
            CreateIndex("dbo.Tb_PiL_PickingListTransferInformation", "AutoTransporteId_FK");
            CreateIndex("dbo.Tb_PiL_PickingListTransferInformation", "IdentificacionVehicularId_FK");
            CreateIndex("dbo.Tb_PiL_PickingListTransferInformation", "SeguroId_FK");
            CreateIndex("dbo.Tb_PiL_PickingListTransferInformation", "RemolqueId_Fk");
            CreateIndex("dbo.Tb_PiL_PickingListTransferInformation", "TiposFiguraTransporteId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "TiposFiguraTransporteId_FK" });
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "RemolqueId_Fk" });
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "SeguroId_FK" });
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "IdentificacionVehicularId_FK" });
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "AutoTransporteId_FK" });
            AlterColumn("dbo.Tb_PiL_PickingListTransferInformation", "TiposFiguraTransporteId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_PiL_PickingListTransferInformation", "RemolqueId_Fk", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_PiL_PickingListTransferInformation", "SeguroId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_PiL_PickingListTransferInformation", "IdentificacionVehicularId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_PiL_PickingListTransferInformation", "AutoTransporteId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_PiL_PickingListTransferInformation", "TiposFiguraTransporteId_FK");
            CreateIndex("dbo.Tb_PiL_PickingListTransferInformation", "RemolqueId_Fk");
            CreateIndex("dbo.Tb_PiL_PickingListTransferInformation", "SeguroId_FK");
            CreateIndex("dbo.Tb_PiL_PickingListTransferInformation", "IdentificacionVehicularId_FK");
            CreateIndex("dbo.Tb_PiL_PickingListTransferInformation", "AutoTransporteId_FK");
        }
    }
}
