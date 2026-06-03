namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CustodyMarkup_RC : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_LO_Logistic", "Custody", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_PO_PurchaseOrderItem", "Markup", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PO_PurchaseOrderItem", "Markup");
            DropColumn("dbo.Tb_LO_Logistic", "Custody");
        }
    }
}
