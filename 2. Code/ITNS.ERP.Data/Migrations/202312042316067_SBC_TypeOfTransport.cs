namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_TypeOfTransport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_TypeOfTransport", "ReservationRequired", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_TypeOfTransport", "ReservationRequired");
        }
    }
}
