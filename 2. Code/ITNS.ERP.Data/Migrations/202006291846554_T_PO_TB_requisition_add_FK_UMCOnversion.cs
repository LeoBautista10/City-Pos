namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class T_PO_TB_requisition_add_FK_UMCOnversion : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrderItem", "UnitOfMeasureConversionId_FK", c => c.Int());
            AddColumn("dbo.Tb_Req_RequisitionItem", "UnitOfMeasureConversionId_FK", c => c.Int());
            CreateIndex("dbo.Tb_PO_PurchaseOrderItem", "UnitOfMeasureConversionId_FK");
            CreateIndex("dbo.Tb_Req_RequisitionItem", "UnitOfMeasureConversionId_FK");
            AddForeignKey("dbo.Tb_Req_RequisitionItem", "UnitOfMeasureConversionId_FK", "dbo.Tb_Cat_UnitOfMeasureConversion", "Id");
            AddForeignKey("dbo.Tb_PO_PurchaseOrderItem", "UnitOfMeasureConversionId_FK", "dbo.Tb_Cat_UnitOfMeasureConversion", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PO_PurchaseOrderItem", "UnitOfMeasureConversionId_FK", "dbo.Tb_Cat_UnitOfMeasureConversion");
            DropForeignKey("dbo.Tb_Req_RequisitionItem", "UnitOfMeasureConversionId_FK", "dbo.Tb_Cat_UnitOfMeasureConversion");
            DropIndex("dbo.Tb_Req_RequisitionItem", new[] { "UnitOfMeasureConversionId_FK" });
            DropIndex("dbo.Tb_PO_PurchaseOrderItem", new[] { "UnitOfMeasureConversionId_FK" });
            DropColumn("dbo.Tb_Req_RequisitionItem", "UnitOfMeasureConversionId_FK");
            DropColumn("dbo.Tb_PO_PurchaseOrderItem", "UnitOfMeasureConversionId_FK");
        }
    }
}
