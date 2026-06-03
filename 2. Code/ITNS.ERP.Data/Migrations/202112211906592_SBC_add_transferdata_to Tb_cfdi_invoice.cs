namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_add_transferdata_toTb_cfdi_invoice : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_PiL_PickingListTransferInformation", "AutoTransporteId_FK", "dbo.Tb_Cat_AutoTransporte");
            DropForeignKey("dbo.Tb_PiL_PickingListTransferInformation", "IdentificacionVehicularId_FK", "dbo.Tb_Cat_IdentificacionVehicular");
            DropForeignKey("dbo.Tb_PiL_PickingListTransferInformation", "RemolqueId_FK", "dbo.Tb_Cat_Remolques");
            DropForeignKey("dbo.Tb_PiL_PickingListTransferInformation", "SeguroId_FK", "dbo.Tb_Cat_Seguros");
            DropForeignKey("dbo.Tb_PiL_PickingListTransferInformation", "TiposFiguraTransporteId_FK", "dbo.Tb_Cat_TiposFigura");
            DropForeignKey("dbo.Tb_PiL_PickingListTransferInformation", "PickingListId_FK", "dbo.Tb_PiL_PickingList");
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "PickingListId_FK" });
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "AutoTransporteId_FK" });
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "IdentificacionVehicularId_FK" });
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "SeguroId_FK" });
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "RemolqueId_FK" });
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "TiposFiguraTransporteId_FK" });
            CreateTable(
                "dbo.Tb_CFDI_InvoiceTransferInformation",
                c => new
                    {
                        CFDI_InvoiceId_FK = c.Int(nullable: false),
                        AutoTransporteId_FK = c.Int(),
                        IdentificacionVehicularId_FK = c.Int(),
                        SeguroId_FK = c.Int(),
                        RemolqueId_FK = c.Int(),
                        TiposFiguraTransporteId_FK = c.Int(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.CFDI_InvoiceId_FK)
                .ForeignKey("dbo.Tb_Cat_AutoTransporte", t => t.AutoTransporteId_FK)
                .ForeignKey("dbo.Tb_Cat_IdentificacionVehicular", t => t.IdentificacionVehicularId_FK)
                .ForeignKey("dbo.Tb_Cat_Remolques", t => t.RemolqueId_FK)
                .ForeignKey("dbo.Tb_Cat_Seguros", t => t.SeguroId_FK)
                .ForeignKey("dbo.Tb_Cat_TiposFigura", t => t.TiposFiguraTransporteId_FK)
                .ForeignKey("dbo.Tb_CFDI_Invoice", t => t.CFDI_InvoiceId_FK)
                .Index(t => t.CFDI_InvoiceId_FK)
                .Index(t => t.AutoTransporteId_FK)
                .Index(t => t.IdentificacionVehicularId_FK)
                .Index(t => t.SeguroId_FK)
                .Index(t => t.RemolqueId_FK)
                .Index(t => t.TiposFiguraTransporteId_FK);
            
            DropTable("dbo.Tb_PiL_PickingListTransferInformation");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Tb_PiL_PickingListTransferInformation",
                c => new
                    {
                        PickingListId_FK = c.Int(nullable: false),
                        AutoTransporteId_FK = c.Int(),
                        IdentificacionVehicularId_FK = c.Int(),
                        SeguroId_FK = c.Int(),
                        RemolqueId_FK = c.Int(),
                        TiposFiguraTransporteId_FK = c.Int(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.PickingListId_FK);
            
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation", "CFDI_InvoiceId_FK", "dbo.Tb_CFDI_Invoice");
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation", "TiposFiguraTransporteId_FK", "dbo.Tb_Cat_TiposFigura");
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation", "SeguroId_FK", "dbo.Tb_Cat_Seguros");
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation", "RemolqueId_FK", "dbo.Tb_Cat_Remolques");
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation", "IdentificacionVehicularId_FK", "dbo.Tb_Cat_IdentificacionVehicular");
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation", "AutoTransporteId_FK", "dbo.Tb_Cat_AutoTransporte");
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation", new[] { "TiposFiguraTransporteId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation", new[] { "RemolqueId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation", new[] { "SeguroId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation", new[] { "IdentificacionVehicularId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation", new[] { "AutoTransporteId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation", new[] { "CFDI_InvoiceId_FK" });
            DropTable("dbo.Tb_CFDI_InvoiceTransferInformation");
            CreateIndex("dbo.Tb_PiL_PickingListTransferInformation", "TiposFiguraTransporteId_FK");
            CreateIndex("dbo.Tb_PiL_PickingListTransferInformation", "RemolqueId_FK");
            CreateIndex("dbo.Tb_PiL_PickingListTransferInformation", "SeguroId_FK");
            CreateIndex("dbo.Tb_PiL_PickingListTransferInformation", "IdentificacionVehicularId_FK");
            CreateIndex("dbo.Tb_PiL_PickingListTransferInformation", "AutoTransporteId_FK");
            CreateIndex("dbo.Tb_PiL_PickingListTransferInformation", "PickingListId_FK");
            AddForeignKey("dbo.Tb_PiL_PickingListTransferInformation", "PickingListId_FK", "dbo.Tb_PiL_PickingList", "Id");
            AddForeignKey("dbo.Tb_PiL_PickingListTransferInformation", "TiposFiguraTransporteId_FK", "dbo.Tb_Cat_TiposFigura", "Id");
            AddForeignKey("dbo.Tb_PiL_PickingListTransferInformation", "SeguroId_FK", "dbo.Tb_Cat_Seguros", "Id");
            AddForeignKey("dbo.Tb_PiL_PickingListTransferInformation", "RemolqueId_FK", "dbo.Tb_Cat_Remolques", "Id");
            AddForeignKey("dbo.Tb_PiL_PickingListTransferInformation", "IdentificacionVehicularId_FK", "dbo.Tb_Cat_IdentificacionVehicular", "Id");
            AddForeignKey("dbo.Tb_PiL_PickingListTransferInformation", "AutoTransporteId_FK", "dbo.Tb_Cat_AutoTransporte", "Id");
        }
    }
}
