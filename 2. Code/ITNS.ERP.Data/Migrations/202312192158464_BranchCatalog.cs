namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BranchCatalog : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_Division",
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
                "dbo.Tb_Cat_Plaza",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Legend = c.String(),
                        Cat_CityId_FK = c.Int(nullable: false),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 10),
                        Name = c.String(nullable: false, maxLength: 120),
                        Description = c.String(maxLength: 300),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                        City_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_City", t => t.City_Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => new { t.Cat_CompanyId_FK, t.Code }, unique: true)
                .Index(t => t.City_Id);
            
            CreateTable(
                "dbo.Tb_Cat_Zone",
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
            
            AddColumn("dbo.Tb_WHS_Warehouse", "Cat_BranchClassificationId_FK", c => c.Int());
            AddColumn("dbo.Tb_WHS_Warehouse", "Cat_BranchTypeId_FK", c => c.Int());
            AddColumn("dbo.Tb_WHS_Warehouse", "Cat_ZoneId_FK", c => c.Int());
            AddColumn("dbo.Tb_WHS_Warehouse", "Cat_PlazaId_FK", c => c.Int());
            AddColumn("dbo.Tb_WHS_Warehouse", "Cat_DivisionId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "Branch", c => c.Boolean(nullable: false));
            CreateIndex("dbo.Tb_WHS_Warehouse", "Cat_BranchClassificationId_FK");
            CreateIndex("dbo.Tb_WHS_Warehouse", "Cat_BranchTypeId_FK");
            CreateIndex("dbo.Tb_WHS_Warehouse", "Cat_ZoneId_FK");
            CreateIndex("dbo.Tb_WHS_Warehouse", "Cat_PlazaId_FK");
            CreateIndex("dbo.Tb_WHS_Warehouse", "Cat_DivisionId_FK");
            AddForeignKey("dbo.Tb_WHS_Warehouse", "Cat_BranchClassificationId_FK", "dbo.Tb_Cat_BranchClassification", "Id");
            AddForeignKey("dbo.Tb_WHS_Warehouse", "Cat_BranchTypeId_FK", "dbo.Tb_Cat_BranchType", "Id");
            AddForeignKey("dbo.Tb_WHS_Warehouse", "Cat_DivisionId_FK", "dbo.Tb_Cat_Division", "Id");
            AddForeignKey("dbo.Tb_WHS_Warehouse", "Cat_PlazaId_FK", "dbo.Tb_Cat_Plaza", "Id");
            AddForeignKey("dbo.Tb_WHS_Warehouse", "Cat_ZoneId_FK", "dbo.Tb_Cat_Zone", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_WHS_Warehouse", "Cat_ZoneId_FK", "dbo.Tb_Cat_Zone");
            DropForeignKey("dbo.Tb_Cat_Zone", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_WHS_Warehouse", "Cat_PlazaId_FK", "dbo.Tb_Cat_Plaza");
            DropForeignKey("dbo.Tb_Cat_Plaza", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_Plaza", "City_Id", "dbo.Tb_Cat_City");
            DropForeignKey("dbo.Tb_WHS_Warehouse", "Cat_DivisionId_FK", "dbo.Tb_Cat_Division");
            DropForeignKey("dbo.Tb_Cat_Division", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_WHS_Warehouse", "Cat_BranchTypeId_FK", "dbo.Tb_Cat_BranchType");
            DropForeignKey("dbo.Tb_WHS_Warehouse", "Cat_BranchClassificationId_FK", "dbo.Tb_Cat_BranchClassification");
            DropIndex("dbo.Tb_Cat_Zone", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_Plaza", new[] { "City_Id" });
            DropIndex("dbo.Tb_Cat_Plaza", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_Division", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_WHS_Warehouse", new[] { "Cat_DivisionId_FK" });
            DropIndex("dbo.Tb_WHS_Warehouse", new[] { "Cat_PlazaId_FK" });
            DropIndex("dbo.Tb_WHS_Warehouse", new[] { "Cat_ZoneId_FK" });
            DropIndex("dbo.Tb_WHS_Warehouse", new[] { "Cat_BranchTypeId_FK" });
            DropIndex("dbo.Tb_WHS_Warehouse", new[] { "Cat_BranchClassificationId_FK" });
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "Branch");
            DropColumn("dbo.Tb_WHS_Warehouse", "Cat_DivisionId_FK");
            DropColumn("dbo.Tb_WHS_Warehouse", "Cat_PlazaId_FK");
            DropColumn("dbo.Tb_WHS_Warehouse", "Cat_ZoneId_FK");
            DropColumn("dbo.Tb_WHS_Warehouse", "Cat_BranchTypeId_FK");
            DropColumn("dbo.Tb_WHS_Warehouse", "Cat_BranchClassificationId_FK");
            DropTable("dbo.Tb_Cat_Zone");
            DropTable("dbo.Tb_Cat_Plaza");
            DropTable("dbo.Tb_Cat_Division");
        }
    }
}
