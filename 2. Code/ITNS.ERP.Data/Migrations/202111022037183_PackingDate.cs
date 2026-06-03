namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PackingDate : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_Warehouse_LotItem", "PackingDate", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_WHS_Warehouse_LotItem", "PackingDate");
        }
    }
}
