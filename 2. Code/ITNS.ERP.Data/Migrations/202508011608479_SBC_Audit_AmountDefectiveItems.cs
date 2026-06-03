namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Audit_AmountDefectiveItems : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Inv_InventoryCount", "Amount_DefectiveItem", c => c.Int());
            DropColumn("dbo.Tb_Inv_InventoryCount", "DefectiveItem");
            DropColumn("dbo.Tb_Inv_InventoryItem", "DefectiveItem");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Inv_InventoryItem", "DefectiveItem", c => c.Boolean());
            AddColumn("dbo.Tb_Inv_InventoryCount", "DefectiveItem", c => c.Boolean());
            DropColumn("dbo.Tb_Inv_InventoryCount", "Amount_DefectiveItem");
        }
    }
}
