namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Historical_extraInfo_lenght_300 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_WHS_Warehouse_Historical", "ExtraInfo", c => c.String(maxLength: 300));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_WHS_Warehouse_Historical", "ExtraInfo", c => c.String(maxLength: 20));
        }
    }
}
