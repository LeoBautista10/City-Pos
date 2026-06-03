namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_POItemToTalCases : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrderItem", "TotalCases", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PO_PurchaseOrderItem", "TotalCases");
        }
    }
}
