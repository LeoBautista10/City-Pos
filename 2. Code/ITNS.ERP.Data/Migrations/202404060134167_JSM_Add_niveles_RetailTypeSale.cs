namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_niveles_RetailTypeSale : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_RetailTypeSaleGroupOne",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RetailTypeSaleId_FK = c.Int(nullable: false),
                        Cat_GroupId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Group", t => t.Cat_GroupId_FK)
                .ForeignKey("dbo.Tb_Cat_RetailTypeSale", t => t.RetailTypeSaleId_FK)
                .Index(t => new { t.RetailTypeSaleId_FK, t.Cat_GroupId_FK }, unique: true);
            
            CreateTable(
                "dbo.Tb_Cat_RetailTypeSaleSubGroup",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RetailTypeSaleId_FK = c.Int(nullable: false),
                        Cat_SubGroupId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_RetailTypeSale", t => t.RetailTypeSaleId_FK)
                .ForeignKey("dbo.Tb_Cat_SubGroup", t => t.Cat_SubGroupId_FK)
                .Index(t => new { t.RetailTypeSaleId_FK, t.Cat_SubGroupId_FK }, unique: true);
            
            CreateTable(
                "dbo.Tb_Cat_RetailTypeSaleSubGroupTwo",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RetailTypeSaleId_FK = c.Int(nullable: false),
                        Cat_ThirdGroupId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_RetailTypeSale", t => t.RetailTypeSaleId_FK)
                .ForeignKey("dbo.Tb_Cat_ThirdGroup", t => t.Cat_ThirdGroupId_FK)
                .Index(t => new { t.RetailTypeSaleId_FK, t.Cat_ThirdGroupId_FK }, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleSubGroupTwo", "Cat_ThirdGroupId_FK", "dbo.Tb_Cat_ThirdGroup");
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleSubGroupTwo", "RetailTypeSaleId_FK", "dbo.Tb_Cat_RetailTypeSale");
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleSubGroup", "Cat_SubGroupId_FK", "dbo.Tb_Cat_SubGroup");
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleSubGroup", "RetailTypeSaleId_FK", "dbo.Tb_Cat_RetailTypeSale");
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleGroupOne", "RetailTypeSaleId_FK", "dbo.Tb_Cat_RetailTypeSale");
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleGroupOne", "Cat_GroupId_FK", "dbo.Tb_Cat_Group");
            DropIndex("dbo.Tb_Cat_RetailTypeSaleSubGroupTwo", new[] { "RetailTypeSaleId_FK", "Cat_ThirdGroupId_FK" });
            DropIndex("dbo.Tb_Cat_RetailTypeSaleSubGroup", new[] { "RetailTypeSaleId_FK", "Cat_SubGroupId_FK" });
            DropIndex("dbo.Tb_Cat_RetailTypeSaleGroupOne", new[] { "RetailTypeSaleId_FK", "Cat_GroupId_FK" });
            DropTable("dbo.Tb_Cat_RetailTypeSaleSubGroupTwo");
            DropTable("dbo.Tb_Cat_RetailTypeSaleSubGroup");
            DropTable("dbo.Tb_Cat_RetailTypeSaleGroupOne");
        }
    }
}
