namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class tb_po_PurchaseOrder_add_column_PO_RelatedToAProject : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrder", "PO_RelatedToAProject", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PO_PurchaseOrder", "PO_RelatedToAProject");
        }
    }
}
