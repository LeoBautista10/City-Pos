namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Ecommerce_Clasfifcaciones : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Ecommerce_Cat_Art_Classification_1",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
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
                "dbo.Tb_Ecommerce_Cat_Art_Classification_10",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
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
                "dbo.Tb_Ecommerce_Cat_Art_Classification_11",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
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
                "dbo.Tb_Ecommerce_Cat_Art_Classification_12",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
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
                "dbo.Tb_Ecommerce_Cat_Art_Classification_13",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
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
                "dbo.Tb_Ecommerce_Cat_Art_Classification_14",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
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
                "dbo.Tb_Ecommerce_Cat_Art_Classification_15",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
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
                "dbo.Tb_Ecommerce_Cat_Art_Classification_2",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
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
                "dbo.Tb_Ecommerce_Cat_Art_Classification_3",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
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
                "dbo.Tb_Ecommerce_Cat_Art_Classification_4",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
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
                "dbo.Tb_Ecommerce_Cat_Art_Classification_5",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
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
                "dbo.Tb_Ecommerce_Cat_Art_Classification_6",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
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
                "dbo.Tb_Ecommerce_Cat_Art_Classification_7",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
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
                "dbo.Tb_Ecommerce_Cat_Art_Classification_8",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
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
                "dbo.Tb_Ecommerce_Cat_Art_Classification_9",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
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
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_9", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_8", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_7", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_6", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_5", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_4", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_3", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_2", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_15", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_14", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_13", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_12", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_11", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_10", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_1", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Ecommerce_Cat_Art_Classification_9", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Art_Classification_8", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Art_Classification_7", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Art_Classification_6", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Art_Classification_5", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Art_Classification_4", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Art_Classification_3", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Art_Classification_2", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Art_Classification_15", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Art_Classification_14", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Art_Classification_13", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Art_Classification_12", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Art_Classification_11", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Art_Classification_10", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Art_Classification_1", new[] { "Cat_CompanyId_FK", "Code" });
            DropTable("dbo.Tb_Ecommerce_Cat_Art_Classification_9");
            DropTable("dbo.Tb_Ecommerce_Cat_Art_Classification_8");
            DropTable("dbo.Tb_Ecommerce_Cat_Art_Classification_7");
            DropTable("dbo.Tb_Ecommerce_Cat_Art_Classification_6");
            DropTable("dbo.Tb_Ecommerce_Cat_Art_Classification_5");
            DropTable("dbo.Tb_Ecommerce_Cat_Art_Classification_4");
            DropTable("dbo.Tb_Ecommerce_Cat_Art_Classification_3");
            DropTable("dbo.Tb_Ecommerce_Cat_Art_Classification_2");
            DropTable("dbo.Tb_Ecommerce_Cat_Art_Classification_15");
            DropTable("dbo.Tb_Ecommerce_Cat_Art_Classification_14");
            DropTable("dbo.Tb_Ecommerce_Cat_Art_Classification_13");
            DropTable("dbo.Tb_Ecommerce_Cat_Art_Classification_12");
            DropTable("dbo.Tb_Ecommerce_Cat_Art_Classification_11");
            DropTable("dbo.Tb_Ecommerce_Cat_Art_Classification_10");
            DropTable("dbo.Tb_Ecommerce_Cat_Art_Classification_1");
        }
    }
}
