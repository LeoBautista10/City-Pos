namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class add_shiptoProvider : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Provider", "Shipto_Cat_CityId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Provider", "Shipto_Street", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_Cat_Provider", "Shipto_OutdoorNumber", c => c.String(maxLength: 10));
            AddColumn("dbo.Tb_Cat_Provider", "Shipto_InteriorNumber", c => c.String(maxLength: 10));
            AddColumn("dbo.Tb_Cat_Provider", "Shipto_ReferenceStreet", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_Provider", "Shipto_Colony", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_Cat_Provider", "Shipto_PostalCode", c => c.Int());
            AddColumn("dbo.Tb_Cat_Provider", "Shipto_PhoneNumber", c => c.String(maxLength: 300));
            CreateIndex("dbo.Tb_Cat_Provider", "Shipto_Cat_CityId_FK");
            AddForeignKey("dbo.Tb_Cat_Provider", "Shipto_Cat_CityId_FK", "dbo.Tb_Cat_City", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Provider", "Shipto_Cat_CityId_FK", "dbo.Tb_Cat_City");
            DropIndex("dbo.Tb_Cat_Provider", new[] { "Shipto_Cat_CityId_FK" });
            DropColumn("dbo.Tb_Cat_Provider", "Shipto_PhoneNumber");
            DropColumn("dbo.Tb_Cat_Provider", "Shipto_PostalCode");
            DropColumn("dbo.Tb_Cat_Provider", "Shipto_Colony");
            DropColumn("dbo.Tb_Cat_Provider", "Shipto_ReferenceStreet");
            DropColumn("dbo.Tb_Cat_Provider", "Shipto_InteriorNumber");
            DropColumn("dbo.Tb_Cat_Provider", "Shipto_OutdoorNumber");
            DropColumn("dbo.Tb_Cat_Provider", "Shipto_Street");
            DropColumn("dbo.Tb_Cat_Provider", "Shipto_Cat_CityId_FK");
        }
    }
}
