namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_PO_remove_columns_multiload : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Tb_PO_PurchaseOrder", "MultipleLoad_PO");
            DropColumn("dbo.Tb_PO_PurchaseOrder", "MultipleLoad_Quantity");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrder", "MultipleLoad_Quantity", c => c.Int());
            AddColumn("dbo.Tb_PO_PurchaseOrder", "MultipleLoad_PO", c => c.Boolean());
        }
    }
}
