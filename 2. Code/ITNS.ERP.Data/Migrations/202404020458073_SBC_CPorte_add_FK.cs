namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CPorte_add_FK : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "Sys_SAT_CPorteReginemAduaneroId_FK", c => c.Int());
            AddColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "IdCCP", c => c.String(maxLength: 40));
            AddColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "Sys_SAT_CPorte_TipoMateriaId_FK", c => c.Int());
            AddColumn("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsPedimentos", "Sys_SAT_CPorte_TipoDocId_FK", c => c.Int());
            AddColumn("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsPedimentos", "IdentDocAduanero", c => c.String(maxLength: 10));
            CreateIndex("dbo.Tb_CFDI_InvoiceTransferInformation", "Sys_SAT_CPorteReginemAduaneroId_FK");
            CreateIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "Sys_SAT_CPorte_TipoMateriaId_FK");
            CreateIndex("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsPedimentos", "Sys_SAT_CPorte_TipoDocId_FK");
            AddForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsPedimentos", "Sys_SAT_CPorte_TipoDocId_FK", "dbo.Tb_Sys_SAT_CPorte_DocAduaneros", "Id");
            AddForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "Sys_SAT_CPorte_TipoMateriaId_FK", "dbo.Tb_Sys_SAT_CPorte_TipoMateria", "Id");
            AddForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation", "Sys_SAT_CPorteReginemAduaneroId_FK", "dbo.Tb_Sys_SAT_CPorte_RegimenAduanero", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation", "Sys_SAT_CPorteReginemAduaneroId_FK", "dbo.Tb_Sys_SAT_CPorte_RegimenAduanero");
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "Sys_SAT_CPorte_TipoMateriaId_FK", "dbo.Tb_Sys_SAT_CPorte_TipoMateria");
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsPedimentos", "Sys_SAT_CPorte_TipoDocId_FK", "dbo.Tb_Sys_SAT_CPorte_DocAduaneros");
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsPedimentos", new[] { "Sys_SAT_CPorte_TipoDocId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", new[] { "Sys_SAT_CPorte_TipoMateriaId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation", new[] { "Sys_SAT_CPorteReginemAduaneroId_FK" });
            DropColumn("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsPedimentos", "IdentDocAduanero");
            DropColumn("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsPedimentos", "Sys_SAT_CPorte_TipoDocId_FK");
            DropColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "Sys_SAT_CPorte_TipoMateriaId_FK");
            DropColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "IdCCP");
            DropColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "Sys_SAT_CPorteReginemAduaneroId_FK");
        }
    }
}
