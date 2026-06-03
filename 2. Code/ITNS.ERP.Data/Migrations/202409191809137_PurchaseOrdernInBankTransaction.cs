namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PurchaseOrdernInBankTransaction : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Bk_Transaction", "PO_PurchaseOrderId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Bk_Transaction", "PO_PurchaseOrderId_FK");
            AddForeignKey("dbo.Tb_Bk_Transaction", "PO_PurchaseOrderId_FK", "dbo.Tb_PO_PurchaseOrder", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Bk_Transaction", "PO_PurchaseOrderId_FK", "dbo.Tb_PO_PurchaseOrder");
            DropIndex("dbo.Tb_Bk_Transaction", new[] { "PO_PurchaseOrderId_FK" });
            DropColumn("dbo.Tb_Bk_Transaction", "PO_PurchaseOrderId_FK");
        }
    }
}
