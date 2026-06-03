namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_PO_add_Incpo : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrder", "IncPO", c => c.String(maxLength: 10));
            CreateIndex("dbo.Tb_PO_PurchaseOrder", "IncPO");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_PO_PurchaseOrder", new[] { "IncPO" });
            DropColumn("dbo.Tb_PO_PurchaseOrder", "IncPO");
        }
    }
}
