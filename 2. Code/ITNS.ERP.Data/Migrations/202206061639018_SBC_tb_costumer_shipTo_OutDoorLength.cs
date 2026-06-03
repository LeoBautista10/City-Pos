namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_tb_costumer_shipTo_OutDoorLength : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_CustomerShipTo", "OutdoorNumber", c => c.String(maxLength: 15));
            AlterColumn("dbo.Tb_Cat_CustomerShipTo", "InteriorNumber", c => c.String(maxLength: 15));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_CustomerShipTo", "InteriorNumber", c => c.String(maxLength: 10));
            AlterColumn("dbo.Tb_Cat_CustomerShipTo", "OutdoorNumber", c => c.String(nullable: false, maxLength: 10));
        }
    }
}
