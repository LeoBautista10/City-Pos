namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_OutdoorNumber_HasMaxLength120 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_CustomerShipTo", "OutdoorNumber", c => c.String(maxLength: 120));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_CustomerShipTo", "OutdoorNumber", c => c.String(maxLength: 15));
        }
    }
}
