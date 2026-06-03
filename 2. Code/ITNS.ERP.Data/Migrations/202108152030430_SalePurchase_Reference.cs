namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SalePurchase_Reference : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Tb_SA_Sale", "PursherOrderId_FK");
            AddForeignKey("dbo.Tb_SA_Sale", "PursherOrderId_FK", "dbo.Tb_PO_PurchaseOrder", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_Sale", "PursherOrderId_FK", "dbo.Tb_PO_PurchaseOrder");
            DropIndex("dbo.Tb_SA_Sale", new[] { "PursherOrderId_FK" });
        }
    }
}
