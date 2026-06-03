namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ToleranceDocumentLotToItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_DcW_DocumentWarehouseItem", "ToleranceA", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_DcW_DocumentWarehouseItem", "ToleranceB", c => c.Decimal(precision: 18, scale: 2));
            DropColumn("dbo.Tb_DcW_DocumentWarehouseItemLot", "ToleranceA");
            DropColumn("dbo.Tb_DcW_DocumentWarehouseItemLot", "ToleranceB");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_DcW_DocumentWarehouseItemLot", "ToleranceB", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_DcW_DocumentWarehouseItemLot", "ToleranceA", c => c.Decimal(precision: 18, scale: 2));
            DropColumn("dbo.Tb_DcW_DocumentWarehouseItem", "ToleranceB");
            DropColumn("dbo.Tb_DcW_DocumentWarehouseItem", "ToleranceA");
        }
    }
}
