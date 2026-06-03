namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TAL_Tables_Of_Logistic : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_LO_Logistic",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PO_PurchaseOrderId_FK = c.Int(nullable: false),
                        Sys_StatusId_FK = c.Int(nullable: false),
                        Cat_CargoShip_CId_FK = c.Int(nullable: false),
                        ETD = c.DateTime(nullable: false),
                        Cat_CargoShip_DId_FK = c.Int(nullable: false),
                        ETA = c.DateTime(nullable: false),
                        Cat_NavieraId_FK = c.Int(),
                        Container = c.String(nullable: false, maxLength: 50),
                        BL = c.String(maxLength: 50),
                        Booking = c.String(maxLength: 50),
                        seal_numbers = c.String(maxLength: 50),
                        Comments = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_CargoShip", t => t.Cat_CargoShip_CId_FK)
                .ForeignKey("dbo.Tb_Cat_CargoShip", t => t.Cat_CargoShip_DId_FK)
                .ForeignKey("dbo.Tb_Sys_LogisticStatus", t => t.Sys_StatusId_FK)
                .ForeignKey("dbo.Tb_Cat_Naviera", t => t.Cat_NavieraId_FK)
                .ForeignKey("dbo.Tb_PO_PurchaseOrder", t => t.PO_PurchaseOrderId_FK)
                .Index(t => t.PO_PurchaseOrderId_FK)
                .Index(t => t.Sys_StatusId_FK)
                .Index(t => t.Cat_CargoShip_CId_FK)
                .Index(t => t.Cat_CargoShip_DId_FK)
                .Index(t => t.Cat_NavieraId_FK);
            
            CreateTable(
                "dbo.Tb_LO_LogisticFile",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Log_LogisticId_FK = c.Int(nullable: false),
                        Cat_TypeFileId_FK = c.Int(nullable: false),
                        Name = c.String(nullable: false),
                        Comment = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_LO_Logistic", t => t.Log_LogisticId_FK)
                .ForeignKey("dbo.Tb_Cat_TypeFile", t => t.Cat_TypeFileId_FK)
                .Index(t => t.Log_LogisticId_FK)
                .Index(t => t.Cat_TypeFileId_FK);
            
            CreateTable(
                "dbo.Tb_Sys_LogisticStatus",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 120),
                        Group = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cat_Naviera",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 10),
                        Name = c.String(nullable: false, maxLength: 120),
                        Description = c.String(maxLength: 300),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => t.Cat_CompanyId_FK);
            
            CreateTable(
                "dbo.Tb_Sys_ TypeLogistic",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 10),
                        Name = c.String(nullable: false, maxLength: 120),
                        Description = c.String(maxLength: 300),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "Logistic", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_LO_Logistic", "PO_PurchaseOrderId_FK", "dbo.Tb_PO_PurchaseOrder");
            DropForeignKey("dbo.Tb_LO_Logistic", "Cat_NavieraId_FK", "dbo.Tb_Cat_Naviera");
            DropForeignKey("dbo.Tb_Cat_Naviera", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_LO_Logistic", "Sys_StatusId_FK", "dbo.Tb_Sys_LogisticStatus");
            DropForeignKey("dbo.Tb_LO_LogisticFile", "Cat_TypeFileId_FK", "dbo.Tb_Cat_TypeFile");
            DropForeignKey("dbo.Tb_LO_LogisticFile", "Log_LogisticId_FK", "dbo.Tb_LO_Logistic");
            DropForeignKey("dbo.Tb_LO_Logistic", "Cat_CargoShip_DId_FK", "dbo.Tb_Cat_CargoShip");
            DropForeignKey("dbo.Tb_LO_Logistic", "Cat_CargoShip_CId_FK", "dbo.Tb_Cat_CargoShip");
            DropIndex("dbo.Tb_Cat_Naviera", new[] { "Cat_CompanyId_FK" });
            DropIndex("dbo.Tb_LO_LogisticFile", new[] { "Cat_TypeFileId_FK" });
            DropIndex("dbo.Tb_LO_LogisticFile", new[] { "Log_LogisticId_FK" });
            DropIndex("dbo.Tb_LO_Logistic", new[] { "Cat_NavieraId_FK" });
            DropIndex("dbo.Tb_LO_Logistic", new[] { "Cat_CargoShip_DId_FK" });
            DropIndex("dbo.Tb_LO_Logistic", new[] { "Cat_CargoShip_CId_FK" });
            DropIndex("dbo.Tb_LO_Logistic", new[] { "Sys_StatusId_FK" });
            DropIndex("dbo.Tb_LO_Logistic", new[] { "PO_PurchaseOrderId_FK" });
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "Logistic");
            DropTable("dbo.Tb_Sys_ TypeLogistic");
            DropTable("dbo.Tb_Cat_Naviera");
            DropTable("dbo.Tb_Sys_LogisticStatus");
            DropTable("dbo.Tb_LO_LogisticFile");
            DropTable("dbo.Tb_LO_Logistic");
        }
    }
}
