namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_add_tb_SummaryClosedCOntract_FK_POExternal : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_PO_SummaryClosedContracts", "PurchaseOrderId_FK", "dbo.Tb_PO_PurchaseOrder");
            DropIndex("dbo.Tb_PO_SummaryClosedContracts", new[] { "PurchaseOrderId_FK" });
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "PurchaseOrderExternalId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_PO_SummaryClosedContracts", "PurchaseOrderExternalId_FK");
            AddForeignKey("dbo.Tb_PO_SummaryClosedContracts", "PurchaseOrderExternalId_FK", "dbo.Tb_PO_PurchaseOrderExternal", "Id");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "PurchaseOrderId_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "PurchaseOrderId_FK", c => c.Int(nullable: false));
            DropForeignKey("dbo.Tb_PO_SummaryClosedContracts", "PurchaseOrderExternalId_FK", "dbo.Tb_PO_PurchaseOrderExternal");
            DropIndex("dbo.Tb_PO_SummaryClosedContracts", new[] { "PurchaseOrderExternalId_FK" });
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "PurchaseOrderExternalId_FK");
            CreateIndex("dbo.Tb_PO_SummaryClosedContracts", "PurchaseOrderId_FK");
            AddForeignKey("dbo.Tb_PO_SummaryClosedContracts", "PurchaseOrderId_FK", "dbo.Tb_PO_PurchaseOrder", "Id");
        }
    }
}
