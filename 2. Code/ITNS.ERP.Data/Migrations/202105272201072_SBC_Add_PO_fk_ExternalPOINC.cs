namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Add_PO_fk_ExternalPOINC : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrder", "PO_PurchaseOrderExternalINCId_FK", c => c.Int());
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "INC_PO", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_PO_PurchaseOrder", "PO_PurchaseOrderExternalINCId_FK");
            AddForeignKey("dbo.Tb_PO_PurchaseOrder", "PO_PurchaseOrderExternalINCId_FK", "dbo.Tb_PO_PurchaseOrderExternal", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PO_PurchaseOrder", "PO_PurchaseOrderExternalINCId_FK", "dbo.Tb_PO_PurchaseOrderExternal");
            DropIndex("dbo.Tb_PO_PurchaseOrder", new[] { "PO_PurchaseOrderExternalINCId_FK" });
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "INC_PO");
            DropColumn("dbo.Tb_PO_PurchaseOrder", "PO_PurchaseOrderExternalINCId_FK");
        }
    }
}
