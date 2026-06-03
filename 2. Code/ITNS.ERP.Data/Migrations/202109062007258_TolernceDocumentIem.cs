namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TolernceDocumentIem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_DcW_DocumentWarehouseItemLot", "ToleranceA", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_DcW_DocumentWarehouseItemLot", "ToleranceB", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_DcW_DocumentWarehouseItemLot", "ToleranceB");
            DropColumn("dbo.Tb_DcW_DocumentWarehouseItemLot", "ToleranceA");
        }
    }
}
