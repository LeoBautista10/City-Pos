namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ArticleNewCatalog : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cat_Article", new[] { "Cat_CompanyId_FK", "Code" });
            CreateTable(
                "dbo.Tb_Cat_Art_Classification_1",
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
                "dbo.Tb_Cat_Art_Classification_2",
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
                "dbo.Tb_Cat_Art_Classification_3",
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
                "dbo.Tb_Cat_Art_Classification_4",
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
                "dbo.Tb_Cat_Art_Classification_5",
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
            
            AddColumn("dbo.Tb_Cat_Article", "ArtForBox", c => c.Int());
            AddColumn("dbo.Tb_Cat_Article", "Volume", c => c.Decimal(precision: 18, scale: 8));
            AddColumn("dbo.Tb_Cat_Article", "Weight", c => c.Decimal(precision: 18, scale: 8));
            AddColumn("dbo.Tb_Cat_Article", "ConditionWarehouse", c => c.String(maxLength: 500));
            AddColumn("dbo.Tb_Cat_Article", "Cat_Classification_1Id_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Article", "Cat_Classification_2Id_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Article", "Cat_Classification_3Id_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Article", "Cat_Classification_4Id_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_Article", "Cat_Classification_5Id_FK", c => c.Int());
            AlterColumn("dbo.Tb_Cat_Article", "Code", c => c.String(nullable: false, maxLength: 50));
            CreateIndex("dbo.Tb_Cat_Article", new[] { "Cat_CompanyId_FK", "Code" }, unique: true);
            CreateIndex("dbo.Tb_Cat_Article", "Cat_Classification_1Id_FK");
            CreateIndex("dbo.Tb_Cat_Article", "Cat_Classification_2Id_FK");
            CreateIndex("dbo.Tb_Cat_Article", "Cat_Classification_3Id_FK");
            CreateIndex("dbo.Tb_Cat_Article", "Cat_Classification_4Id_FK");
            CreateIndex("dbo.Tb_Cat_Article", "Cat_Classification_5Id_FK");
            AddForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_1Id_FK", "dbo.Tb_Cat_Art_Classification_1", "Id");
            AddForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_2Id_FK", "dbo.Tb_Cat_Art_Classification_2", "Id");
            AddForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_3Id_FK", "dbo.Tb_Cat_Art_Classification_3", "Id");
            AddForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_4Id_FK", "dbo.Tb_Cat_Art_Classification_4", "Id");
            AddForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_5Id_FK", "dbo.Tb_Cat_Art_Classification_5", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_5Id_FK", "dbo.Tb_Cat_Art_Classification_5");
            DropForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_4Id_FK", "dbo.Tb_Cat_Art_Classification_4");
            DropForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_3Id_FK", "dbo.Tb_Cat_Art_Classification_3");
            DropForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_2Id_FK", "dbo.Tb_Cat_Art_Classification_2");
            DropForeignKey("dbo.Tb_Cat_Article", "Cat_Classification_1Id_FK", "dbo.Tb_Cat_Art_Classification_1");
            DropForeignKey("dbo.Tb_Cat_Art_Classification_5", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_Art_Classification_4", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_Art_Classification_3", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_Art_Classification_2", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_Art_Classification_1", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_Art_Classification_5", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_Art_Classification_4", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_Art_Classification_3", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_Art_Classification_2", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_Art_Classification_1", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_Article", new[] { "Cat_Classification_5Id_FK" });
            DropIndex("dbo.Tb_Cat_Article", new[] { "Cat_Classification_4Id_FK" });
            DropIndex("dbo.Tb_Cat_Article", new[] { "Cat_Classification_3Id_FK" });
            DropIndex("dbo.Tb_Cat_Article", new[] { "Cat_Classification_2Id_FK" });
            DropIndex("dbo.Tb_Cat_Article", new[] { "Cat_Classification_1Id_FK" });
            DropIndex("dbo.Tb_Cat_Article", new[] { "Cat_CompanyId_FK", "Code" });
            AlterColumn("dbo.Tb_Cat_Article", "Code", c => c.String(nullable: false, maxLength: 20));
            DropColumn("dbo.Tb_Cat_Article", "Cat_Classification_5Id_FK");
            DropColumn("dbo.Tb_Cat_Article", "Cat_Classification_4Id_FK");
            DropColumn("dbo.Tb_Cat_Article", "Cat_Classification_3Id_FK");
            DropColumn("dbo.Tb_Cat_Article", "Cat_Classification_2Id_FK");
            DropColumn("dbo.Tb_Cat_Article", "Cat_Classification_1Id_FK");
            DropColumn("dbo.Tb_Cat_Article", "ConditionWarehouse");
            DropColumn("dbo.Tb_Cat_Article", "Weight");
            DropColumn("dbo.Tb_Cat_Article", "Volume");
            DropColumn("dbo.Tb_Cat_Article", "ArtForBox");
            DropTable("dbo.Tb_Cat_Art_Classification_5");
            DropTable("dbo.Tb_Cat_Art_Classification_4");
            DropTable("dbo.Tb_Cat_Art_Classification_3");
            DropTable("dbo.Tb_Cat_Art_Classification_2");
            DropTable("dbo.Tb_Cat_Art_Classification_1");
            CreateIndex("dbo.Tb_Cat_Article", new[] { "Cat_CompanyId_FK", "Code" }, unique: true);
        }
    }
}
