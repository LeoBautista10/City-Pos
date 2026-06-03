namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_WHS_Warehouse_LotItem_HasPrecision : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_WHS_Warehouse_LotItem", "BoxAverangeWeight", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_WHS_Warehouse_LotItem", "BoxAverangeWeight", c => c.Decimal(precision: 18, scale: 2));
        }
    }
}
