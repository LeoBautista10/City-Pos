namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_columns_POExternal_tb_PO_Orders : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrder", "PO_External", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_PO_PurchaseOrder", "PurchaseOrderExternalId_FK", c => c.Int());
            CreateIndex("dbo.Tb_PO_PurchaseOrder", "PurchaseOrderExternalId_FK");
            AddForeignKey("dbo.Tb_PO_PurchaseOrder", "PurchaseOrderExternalId_FK", "dbo.Tb_PO_PurchaseOrderExternal", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PO_PurchaseOrder", "PurchaseOrderExternalId_FK", "dbo.Tb_PO_PurchaseOrderExternal");
            DropIndex("dbo.Tb_PO_PurchaseOrder", new[] { "PurchaseOrderExternalId_FK" });
            DropColumn("dbo.Tb_PO_PurchaseOrder", "PurchaseOrderExternalId_FK");
            DropColumn("dbo.Tb_PO_PurchaseOrder", "PO_External");
        }
    }
}
