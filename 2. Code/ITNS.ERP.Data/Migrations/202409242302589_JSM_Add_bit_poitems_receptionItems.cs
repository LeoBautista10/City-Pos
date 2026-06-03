namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_bit_poitems_receptionItems : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_RE_ReceptionItem", "Hidden", c => c.Boolean(nullable: false,defaultValue:false));
            AddColumn("dbo.Tb_PO_PurchaseOrderItem", "Hidden", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PO_PurchaseOrderItem", "Hidden");
            DropColumn("dbo.Tb_RE_ReceptionItem", "Hidden");
        }
    }
}
