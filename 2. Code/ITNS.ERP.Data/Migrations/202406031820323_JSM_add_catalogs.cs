namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_add_catalogs : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_Art_Classification_10",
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
                "dbo.Tb_Cat_Art_Classification_11",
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
                "dbo.Tb_Cat_Art_Classification_12",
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
                "dbo.Tb_Cat_Art_Classification_13",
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
                "dbo.Tb_Cat_Art_Classification_14",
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
                "dbo.Tb_Cat_Art_Classification_15",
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
                "dbo.Tb_Cat_Art_Classification_6",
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
                "dbo.Tb_Cat_Art_Classification_7",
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
                "dbo.Tb_Cat_Art_Classification_8",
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
                "dbo.Tb_Cat_Art_Classification_9",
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
            
            AddColumn("dbo.Tb_Cat_Article", "Cat_Classification_6Id_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Article", "Cat_Classification_7Id_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Article", "Cat_Classification_8Id_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Article", "Cat_Classification_9Id_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Article", "Cat_Classification_10Id_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Article", "Cat_Classification_11Id_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Article", "Cat_Classification_12Id_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Article", "Cat_Classification_13Id_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Article", "Cat_Classification_14Id_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Article", "Cat_Classification_15Id_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Article", "Cat_Classification_6Id_FK");
            CreateIndex("dbo.Tb_Cat_Article", "Cat_Classification_7Id_FK");
            CreateIndex("dbo.Tb_Cat_Article", "Cat_Classification_8Id_FK");
            CreateIndex("dbo.Tb_Cat_Article", "Cat_Classification_9Id_FK");
            CreateIndex("dbo.Tb_Cat_Article", "Cat_Classification_10Id_FK");
            CreateIndex("dbo.Tb_Cat_Article", "Cat_Classification_11Id_FK");
            CreateIndex("dbo.Tb_Cat_Article", "Cat_Classification_12Id_FK");
            CreateIndex("dbo.Tb_Cat_Article", "Cat_Classification_13Id_FK");
            CreateIndex("dbo.Tb_Cat_Article", "Cat_Classification_14Id_FK");
            CreateIndex("dbo.Tb_Cat_Article", "Cat_Classification_15Id_FK");
            AddForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_10Id_FK", "dbo.Tb_Cat_Art_Classification_10", "Id");
            AddForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_11Id_FK", "dbo.Tb_Cat_Art_Classification_11", "Id");
            AddForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_12Id_FK", "dbo.Tb_Cat_Art_Classification_12", "Id");
            AddForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_13Id_FK", "dbo.Tb_Cat_Art_Classification_13", "Id");
            AddForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_14Id_FK", "dbo.Tb_Cat_Art_Classification_14", "Id");
            AddForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_15Id_FK", "dbo.Tb_Cat_Art_Classification_15", "Id");
            AddForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_6Id_FK", "dbo.Tb_Cat_Art_Classification_6", "Id");
            AddForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_7Id_FK", "dbo.Tb_Cat_Art_Classification_7", "Id");
            AddForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_8Id_FK", "dbo.Tb_Cat_Art_Classification_8", "Id");
            AddForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_9Id_FK", "dbo.Tb_Cat_Art_Classification_9", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_9Id_FK", "dbo.Tb_Cat_Art_Classification_9");
            DropForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_8Id_FK", "dbo.Tb_Cat_Art_Classification_8");
            DropForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_7Id_FK", "dbo.Tb_Cat_Art_Classification_7");
            DropForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_6Id_FK", "dbo.Tb_Cat_Art_Classification_6");
            DropForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_15Id_FK", "dbo.Tb_Cat_Art_Classification_15");
            DropForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_14Id_FK", "dbo.Tb_Cat_Art_Classification_14");
            DropForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_13Id_FK", "dbo.Tb_Cat_Art_Classification_13");
            DropForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_12Id_FK", "dbo.Tb_Cat_Art_Classification_12");
            DropForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_11Id_FK", "dbo.Tb_Cat_Art_Classification_11");
            DropForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_10Id_FK", "dbo.Tb_Cat_Art_Classification_10");
            DropForeignKey("dbo.Tb_Cat_Art_Classification_9", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_Art_Classification_8", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_Art_Classification_7", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_Art_Classification_6", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_Art_Classification_15", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_Art_Classification_14", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_Art_Classification_13", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_Art_Classification_12", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_Art_Classification_11", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_Art_Classification_10", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_Art_Classification_9", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_Art_Classification_8", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_Art_Classification_7", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_Art_Classification_6", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_Art_Classification_15", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_Art_Classification_14", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_Art_Classification_13", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_Art_Classification_12", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_Art_Classification_11", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_Art_Classification_10", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_Article", new[] { "Cat_Classification_15Id_FK" });
            DropIndex("dbo.Tb_Cat_Article", new[] { "Cat_Classification_14Id_FK" });
            DropIndex("dbo.Tb_Cat_Article", new[] { "Cat_Classification_13Id_FK" });
            DropIndex("dbo.Tb_Cat_Article", new[] { "Cat_Classification_12Id_FK" });
            DropIndex("dbo.Tb_Cat_Article", new[] { "Cat_Classification_11Id_FK" });
            DropIndex("dbo.Tb_Cat_Article", new[] { "Cat_Classification_10Id_FK" });
            DropIndex("dbo.Tb_Cat_Article", new[] { "Cat_Classification_9Id_FK" });
            DropIndex("dbo.Tb_Cat_Article", new[] { "Cat_Classification_8Id_FK" });
            DropIndex("dbo.Tb_Cat_Article", new[] { "Cat_Classification_7Id_FK" });
            DropIndex("dbo.Tb_Cat_Article", new[] { "Cat_Classification_6Id_FK" });
            DropColumn("dbo.Tb_Cat_Article", "Cat_Classification_15Id_FK");
            DropColumn("dbo.Tb_Cat_Article", "Cat_Classification_14Id_FK");
            DropColumn("dbo.Tb_Cat_Article", "Cat_Classification_13Id_FK");
            DropColumn("dbo.Tb_Cat_Article", "Cat_Classification_12Id_FK");
            DropColumn("dbo.Tb_Cat_Article", "Cat_Classification_11Id_FK");
            DropColumn("dbo.Tb_Cat_Article", "Cat_Classification_10Id_FK");
            DropColumn("dbo.Tb_Cat_Article", "Cat_Classification_9Id_FK");
            DropColumn("dbo.Tb_Cat_Article", "Cat_Classification_8Id_FK");
            DropColumn("dbo.Tb_Cat_Article", "Cat_Classification_7Id_FK");
            DropColumn("dbo.Tb_Cat_Article", "Cat_Classification_6Id_FK");
            DropTable("dbo.Tb_Cat_Art_Classification_9");
            DropTable("dbo.Tb_Cat_Art_Classification_8");
            DropTable("dbo.Tb_Cat_Art_Classification_7");
            DropTable("dbo.Tb_Cat_Art_Classification_6");
            DropTable("dbo.Tb_Cat_Art_Classification_15");
            DropTable("dbo.Tb_Cat_Art_Classification_14");
            DropTable("dbo.Tb_Cat_Art_Classification_13");
            DropTable("dbo.Tb_Cat_Art_Classification_12");
            DropTable("dbo.Tb_Cat_Art_Classification_11");
            DropTable("dbo.Tb_Cat_Art_Classification_10");
        }
    }
}
