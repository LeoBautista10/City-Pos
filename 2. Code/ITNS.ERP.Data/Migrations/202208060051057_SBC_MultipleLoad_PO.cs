namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_MultipleLoad_PO : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrder", "MultipleLoad_PO", c => c.Boolean());
            AddColumn("dbo.Tb_PO_PurchaseOrder", "MultipleLoad_Quantity", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PO_PurchaseOrder", "MultipleLoad_Quantity");
            DropColumn("dbo.Tb_PO_PurchaseOrder", "MultipleLoad_PO");
        }
    }
}
