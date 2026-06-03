namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CatFinancialDevice : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_WHS_WarehouseDevice",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        WHS_WarehouseId_FK = c.Int(nullable: false),
                        Cat_DeviceId_FK = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Device", t => t.Cat_DeviceId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.WHS_WarehouseId_FK)
                .Index(t => new { t.WHS_WarehouseId_FK, t.Cat_DeviceId_FK }, unique: true);
            
            CreateTable(
                "dbo.Tb_Cat_Device",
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
                .Index(t => new { t.Cat_CompanyId_FK, t.Code }, unique: true);
            
            CreateTable(
                "dbo.Tb_WHS_WarehouseFinancial",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        WHS_WarehouseId_FK = c.Int(nullable: false),
                        Cat_FinancialId_FK = c.Int(nullable: false),
                        Credential = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Financial", t => t.Cat_FinancialId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.WHS_WarehouseId_FK)
                .Index(t => new { t.WHS_WarehouseId_FK, t.Cat_FinancialId_FK }, unique: true);
            
            CreateTable(
                "dbo.Tb_Cat_Financial",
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
                .Index(t => new { t.Cat_CompanyId_FK, t.Code }, unique: true);
            
            CreateTable(
                "dbo.Tb_Admin_UserFinancial",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Adm_UserId_FK = c.Int(nullable: false),
                        Cat_FinancialId_FK = c.Int(nullable: false),
                        Credential = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Financial", t => t.Cat_FinancialId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Adm_UserId_FK)
                .Index(t => new { t.Adm_UserId_FK, t.Cat_FinancialId_FK }, unique: true);
            
            AddColumn("dbo.Tb_Admin_User", "Cat_PlazaId_FK", c => c.Int());
            AddColumn("dbo.Tb_Admin_User", "CURP", c => c.String());
            AddColumn("dbo.Tb_WHS_Warehouse", "LimitCash", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.Tb_WHS_Warehouse", "LimitEqCredential", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Admin_User", "Cat_PlazaId_FK");
            AddForeignKey("dbo.Tb_Admin_User", "Cat_PlazaId_FK", "dbo.Tb_Cat_Plaza", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Admin_User", "Cat_PlazaId_FK", "dbo.Tb_Cat_Plaza");
            DropForeignKey("dbo.Tb_WHS_WarehouseFinancial", "WHS_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_WHS_WarehouseFinancial", "Cat_FinancialId_FK", "dbo.Tb_Cat_Financial");
            DropForeignKey("dbo.Tb_Admin_UserFinancial", "Adm_UserId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Admin_UserFinancial", "Cat_FinancialId_FK", "dbo.Tb_Cat_Financial");
            DropForeignKey("dbo.Tb_Cat_Financial", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_WHS_WarehouseDevice", "WHS_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_WHS_WarehouseDevice", "Cat_DeviceId_FK", "dbo.Tb_Cat_Device");
            DropForeignKey("dbo.Tb_Cat_Device", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Admin_UserFinancial", new[] { "Adm_UserId_FK", "Cat_FinancialId_FK" });
            DropIndex("dbo.Tb_Cat_Financial", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_WHS_WarehouseFinancial", new[] { "WHS_WarehouseId_FK", "Cat_FinancialId_FK" });
            DropIndex("dbo.Tb_Cat_Device", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_WHS_WarehouseDevice", new[] { "WHS_WarehouseId_FK", "Cat_DeviceId_FK" });
            DropIndex("dbo.Tb_Admin_User", new[] { "Cat_PlazaId_FK" });
            DropColumn("dbo.Tb_WHS_Warehouse", "LimitEqCredential");
            DropColumn("dbo.Tb_WHS_Warehouse", "LimitCash");
            DropColumn("dbo.Tb_Admin_User", "CURP");
            DropColumn("dbo.Tb_Admin_User", "Cat_PlazaId_FK");
            DropTable("dbo.Tb_Admin_UserFinancial");
            DropTable("dbo.Tb_Cat_Financial");
            DropTable("dbo.Tb_WHS_WarehouseFinancial");
            DropTable("dbo.Tb_Cat_Device");
            DropTable("dbo.Tb_WHS_WarehouseDevice");
        }
    }
}
