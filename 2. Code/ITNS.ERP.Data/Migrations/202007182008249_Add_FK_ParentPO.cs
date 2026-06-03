namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_FK_ParentPO : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrder", "PO_ParentId_FK", c => c.Int());
            CreateIndex("dbo.Tb_PO_PurchaseOrder", "PO_ParentId_FK");
            AddForeignKey("dbo.Tb_PO_PurchaseOrder", "PO_ParentId_FK", "dbo.Tb_PO_PurchaseOrder", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PO_PurchaseOrder", "PO_ParentId_FK", "dbo.Tb_PO_PurchaseOrder");
            DropIndex("dbo.Tb_PO_PurchaseOrder", new[] { "PO_ParentId_FK" });
            DropColumn("dbo.Tb_PO_PurchaseOrder", "PO_ParentId_FK");
        }
    }
}
