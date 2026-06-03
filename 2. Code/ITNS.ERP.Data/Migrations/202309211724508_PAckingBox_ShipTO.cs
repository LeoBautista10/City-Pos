namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PAckingBox_ShipTO : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PB_PackingBox_ShipTo",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PB_PackingBoxId_FK = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 120),
                        Cat_CityId_FK = c.Int(),
                        Street = c.String(nullable: false, maxLength: 120),
                        OutdoorNumber = c.String(maxLength: 120),
                        InteriorNumber = c.String(maxLength: 15),
                        ReferenceStreet = c.String(),
                        Colony = c.String(nullable: false, maxLength: 120),
                        PostalCode = c.String(nullable: false, maxLength: 10),
                        PhoneNumber = c.String(maxLength: 120),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_City", t => t.Cat_CityId_FK)
                .ForeignKey("dbo.Tb_PB_PackingBox", t => t.PB_PackingBoxId_FK)
                .Index(t => t.PB_PackingBoxId_FK)
                .Index(t => t.Cat_CityId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PB_PackingBox_ShipTo", "PB_PackingBoxId_FK", "dbo.Tb_PB_PackingBox");
            DropForeignKey("dbo.Tb_PB_PackingBox_ShipTo", "Cat_CityId_FK", "dbo.Tb_Cat_City");
            DropIndex("dbo.Tb_PB_PackingBox_ShipTo", new[] { "Cat_CityId_FK" });
            DropIndex("dbo.Tb_PB_PackingBox_ShipTo", new[] { "PB_PackingBoxId_FK" });
            DropTable("dbo.Tb_PB_PackingBox_ShipTo");
        }
    }
}
