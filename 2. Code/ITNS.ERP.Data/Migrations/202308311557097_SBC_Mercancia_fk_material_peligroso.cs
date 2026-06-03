namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Mercancia_fk_material_peligroso : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "MaterialPeligrosoId_FK", c => c.Int());
            CreateIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "MaterialPeligrosoId_FK");
            AddForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "MaterialPeligrosoId_FK", "dbo.Tb_Sys_SAT_CPorte_MaterialPeligroso", "Id");
            DropColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "CveMaterialPeligroso");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "CveMaterialPeligroso", c => c.String(maxLength: 12));
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "MaterialPeligrosoId_FK", "dbo.Tb_Sys_SAT_CPorte_MaterialPeligroso");
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", new[] { "MaterialPeligrosoId_FK" });
            DropColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "MaterialPeligrosoId_FK");
        }
    }
}
