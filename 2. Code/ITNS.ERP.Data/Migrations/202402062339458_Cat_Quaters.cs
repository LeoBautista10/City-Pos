namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Cat_Quaters : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_Import",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CityId_FK = c.Int(nullable: false),
                        GroupId_FK = c.Int(nullable: false),
                        Payment = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_City", t => t.CityId_FK)
                .ForeignKey("dbo.Tb_Cat_Group", t => t.GroupId_FK)
                .Index(t => t.CityId_FK)
                .Index(t => t.GroupId_FK);
            
            CreateTable(
                "dbo.Tb_Cat_Tariff",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CityId_FK = c.Int(nullable: false),
                        GroupId_FK = c.Int(nullable: false),
                        Payment = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_City", t => t.CityId_FK)
                .ForeignKey("dbo.Tb_Cat_Group", t => t.GroupId_FK)
                .Index(t => t.CityId_FK)
                .Index(t => t.GroupId_FK);
            
            CreateTable(
                "dbo.Tb_Cat_Freight",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        OCityId_FK = c.Int(nullable: false),
                        DCityId_FK = c.Int(nullable: false),
                        Payment = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_City", t => t.DCityId_FK)
                .ForeignKey("dbo.Tb_Cat_City", t => t.OCityId_FK)
                .Index(t => t.OCityId_FK)
                .Index(t => t.DCityId_FK);
            
            AddColumn("dbo.Tb_WHS_Warehouse", "Payment", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_Cat_Class", "Payment", c => c.Decimal(nullable: false, precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Freight", "OCityId_FK", "dbo.Tb_Cat_City");
            DropForeignKey("dbo.Tb_Cat_Freight", "DCityId_FK", "dbo.Tb_Cat_City");
            DropForeignKey("dbo.Tb_Cat_Tariff", "GroupId_FK", "dbo.Tb_Cat_Group");
            DropForeignKey("dbo.Tb_Cat_Tariff", "CityId_FK", "dbo.Tb_Cat_City");
            DropForeignKey("dbo.Tb_Cat_Import", "GroupId_FK", "dbo.Tb_Cat_Group");
            DropForeignKey("dbo.Tb_Cat_Import", "CityId_FK", "dbo.Tb_Cat_City");
            DropIndex("dbo.Tb_Cat_Freight", new[] { "DCityId_FK" });
            DropIndex("dbo.Tb_Cat_Freight", new[] { "OCityId_FK" });
            DropIndex("dbo.Tb_Cat_Tariff", new[] { "GroupId_FK" });
            DropIndex("dbo.Tb_Cat_Tariff", new[] { "CityId_FK" });
            DropIndex("dbo.Tb_Cat_Import", new[] { "GroupId_FK" });
            DropIndex("dbo.Tb_Cat_Import", new[] { "CityId_FK" });
            DropColumn("dbo.Tb_Cat_Class", "Payment");
            DropColumn("dbo.Tb_WHS_Warehouse", "Payment");
            DropTable("dbo.Tb_Cat_Freight");
            DropTable("dbo.Tb_Cat_Tariff");
            DropTable("dbo.Tb_Cat_Import");
        }
    }
}
