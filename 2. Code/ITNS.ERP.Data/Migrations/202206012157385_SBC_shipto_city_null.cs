namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_shipto_city_null : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cat_CustomerShipTo", new[] { "Cat_CityId_FK" });
            AlterColumn("dbo.Tb_Cat_CustomerShipTo", "Cat_CityId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_CustomerShipTo", "Cat_CityId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Cat_CustomerShipTo", new[] { "Cat_CityId_FK" });
            AlterColumn("dbo.Tb_Cat_CustomerShipTo", "Cat_CityId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cat_CustomerShipTo", "Cat_CityId_FK");
        }
    }
}
