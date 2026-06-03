namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_rename_table : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Inv_InventoryDifference", newName: "Tb_Inv_InventoryDifference");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.Tb_Inv_InventoryDifference", newName: "Inv_InventoryDifference");
        }
    }
}
