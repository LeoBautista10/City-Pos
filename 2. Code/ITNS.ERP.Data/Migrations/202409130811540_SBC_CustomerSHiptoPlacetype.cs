namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CustomerSHiptoPlacetype : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CustomerShipTo", "PlaceShipto", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CustomerShipTo", "PlaceShipto");
        }
    }
}
