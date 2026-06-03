namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_InvoiceDtae_Optional_tb_wareohoseLotPallet : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_WHS_Warehouse_LotPallet", "InvoiceDate", c => c.DateTime());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_WHS_Warehouse_LotPallet", "InvoiceDate", c => c.DateTime(nullable: false));
        }
    }
}
