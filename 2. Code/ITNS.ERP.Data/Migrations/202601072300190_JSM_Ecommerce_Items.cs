namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Ecommerce_Items : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Ecommerce_Cat_Article",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 50),
                        Name = c.String(nullable: false, maxLength: 300),
                        NameUS = c.String(maxLength: 300),
                        Description = c.String(maxLength: 300),
                        DescriptionUS = c.String(maxLength: 300),
                        Ecommerce_Cat_SubGroupId_FK = c.Int(nullable: false),
                        Ecommerce_Cat_ThirdGroupId_FK = c.Int(),
                        Ecommerce_Cat_Classification_1Id_FK = c.Int(),
                        Ecommerce_Cat_Classification_2Id_FK = c.Int(),
                        Ecommerce_Cat_Classification_3Id_FK = c.Int(),
                        Ecommerce_Cat_Classification_4Id_FK = c.Int(),
                        Ecommerce_Cat_Classification_5Id_FK = c.Int(),
                        Ecommerce_Cat_Classification_6Id_FK = c.Int(),
                        Ecommerce_Cat_Classification_7Id_FK = c.Int(),
                        Ecommerce_Cat_Classification_8Id_FK = c.Int(),
                        Ecommerce_Cat_Classification_9Id_FK = c.Int(),
                        Ecommerce_Cat_Classification_10Id_FK = c.Int(),
                        Ecommerce_Cat_Classification_11Id_FK = c.Int(),
                        Ecommerce_Cat_Classification_12Id_FK = c.Int(),
                        Ecommerce_Cat_Classification_13Id_FK = c.Int(),
                        Ecommerce_Cat_Classification_14Id_FK = c.Int(),
                        Ecommerce_Cat_Classification_15Id_FK = c.Int(),
                        Existence = c.Decimal(precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Ecommerce_Cat_SubGroup", t => t.Ecommerce_Cat_SubGroupId_FK)
                .ForeignKey("dbo.Tb_Ecommerce_Cat_ThirdGroup", t => t.Ecommerce_Cat_ThirdGroupId_FK)
                .ForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_1", t => t.Ecommerce_Cat_Classification_1Id_FK)
                .ForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_10", t => t.Ecommerce_Cat_Classification_10Id_FK)
                .ForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_11", t => t.Ecommerce_Cat_Classification_11Id_FK)
                .ForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_12", t => t.Ecommerce_Cat_Classification_12Id_FK)
                .ForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_13", t => t.Ecommerce_Cat_Classification_13Id_FK)
                .ForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_14", t => t.Ecommerce_Cat_Classification_14Id_FK)
                .ForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_15", t => t.Ecommerce_Cat_Classification_15Id_FK)
                .ForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_2", t => t.Ecommerce_Cat_Classification_2Id_FK)
                .ForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_3", t => t.Ecommerce_Cat_Classification_3Id_FK)
                .ForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_4", t => t.Ecommerce_Cat_Classification_4Id_FK)
                .ForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_5", t => t.Ecommerce_Cat_Classification_5Id_FK)
                .ForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_6", t => t.Ecommerce_Cat_Classification_6Id_FK)
                .ForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_7", t => t.Ecommerce_Cat_Classification_7Id_FK)
                .ForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_8", t => t.Ecommerce_Cat_Classification_8Id_FK)
                .ForeignKey("dbo.Tb_Ecommerce_Cat_Art_Classification_9", t => t.Ecommerce_Cat_Classification_9Id_FK)
                .Index(t => new { t.Cat_CompanyId_FK, t.Code }, unique: true)
                .Index(t => t.Ecommerce_Cat_SubGroupId_FK)
                .Index(t => t.Ecommerce_Cat_ThirdGroupId_FK)
                .Index(t => t.Ecommerce_Cat_Classification_1Id_FK)
                .Index(t => t.Ecommerce_Cat_Classification_2Id_FK)
                .Index(t => t.Ecommerce_Cat_Classification_3Id_FK)
                .Index(t => t.Ecommerce_Cat_Classification_4Id_FK)
                .Index(t => t.Ecommerce_Cat_Classification_5Id_FK)
                .Index(t => t.Ecommerce_Cat_Classification_6Id_FK)
                .Index(t => t.Ecommerce_Cat_Classification_7Id_FK)
                .Index(t => t.Ecommerce_Cat_Classification_8Id_FK)
                .Index(t => t.Ecommerce_Cat_Classification_9Id_FK)
                .Index(t => t.Ecommerce_Cat_Classification_10Id_FK)
                .Index(t => t.Ecommerce_Cat_Classification_11Id_FK)
                .Index(t => t.Ecommerce_Cat_Classification_12Id_FK)
                .Index(t => t.Ecommerce_Cat_Classification_13Id_FK)
                .Index(t => t.Ecommerce_Cat_Classification_14Id_FK)
                .Index(t => t.Ecommerce_Cat_Classification_15Id_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Article", "Ecommerce_Cat_Classification_9Id_FK", "dbo.Tb_Ecommerce_Cat_Art_Classification_9");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Article", "Ecommerce_Cat_Classification_8Id_FK", "dbo.Tb_Ecommerce_Cat_Art_Classification_8");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Article", "Ecommerce_Cat_Classification_7Id_FK", "dbo.Tb_Ecommerce_Cat_Art_Classification_7");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Article", "Ecommerce_Cat_Classification_6Id_FK", "dbo.Tb_Ecommerce_Cat_Art_Classification_6");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Article", "Ecommerce_Cat_Classification_5Id_FK", "dbo.Tb_Ecommerce_Cat_Art_Classification_5");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Article", "Ecommerce_Cat_Classification_4Id_FK", "dbo.Tb_Ecommerce_Cat_Art_Classification_4");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Article", "Ecommerce_Cat_Classification_3Id_FK", "dbo.Tb_Ecommerce_Cat_Art_Classification_3");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Article", "Ecommerce_Cat_Classification_2Id_FK", "dbo.Tb_Ecommerce_Cat_Art_Classification_2");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Article", "Ecommerce_Cat_Classification_15Id_FK", "dbo.Tb_Ecommerce_Cat_Art_Classification_15");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Article", "Ecommerce_Cat_Classification_14Id_FK", "dbo.Tb_Ecommerce_Cat_Art_Classification_14");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Article", "Ecommerce_Cat_Classification_13Id_FK", "dbo.Tb_Ecommerce_Cat_Art_Classification_13");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Article", "Ecommerce_Cat_Classification_12Id_FK", "dbo.Tb_Ecommerce_Cat_Art_Classification_12");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Article", "Ecommerce_Cat_Classification_11Id_FK", "dbo.Tb_Ecommerce_Cat_Art_Classification_11");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Article", "Ecommerce_Cat_Classification_10Id_FK", "dbo.Tb_Ecommerce_Cat_Art_Classification_10");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Article", "Ecommerce_Cat_Classification_1Id_FK", "dbo.Tb_Ecommerce_Cat_Art_Classification_1");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Article", "Ecommerce_Cat_ThirdGroupId_FK", "dbo.Tb_Ecommerce_Cat_ThirdGroup");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Article", "Ecommerce_Cat_SubGroupId_FK", "dbo.Tb_Ecommerce_Cat_SubGroup");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Article", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Ecommerce_Cat_Article", new[] { "Ecommerce_Cat_Classification_15Id_FK" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Article", new[] { "Ecommerce_Cat_Classification_14Id_FK" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Article", new[] { "Ecommerce_Cat_Classification_13Id_FK" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Article", new[] { "Ecommerce_Cat_Classification_12Id_FK" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Article", new[] { "Ecommerce_Cat_Classification_11Id_FK" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Article", new[] { "Ecommerce_Cat_Classification_10Id_FK" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Article", new[] { "Ecommerce_Cat_Classification_9Id_FK" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Article", new[] { "Ecommerce_Cat_Classification_8Id_FK" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Article", new[] { "Ecommerce_Cat_Classification_7Id_FK" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Article", new[] { "Ecommerce_Cat_Classification_6Id_FK" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Article", new[] { "Ecommerce_Cat_Classification_5Id_FK" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Article", new[] { "Ecommerce_Cat_Classification_4Id_FK" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Article", new[] { "Ecommerce_Cat_Classification_3Id_FK" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Article", new[] { "Ecommerce_Cat_Classification_2Id_FK" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Article", new[] { "Ecommerce_Cat_Classification_1Id_FK" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Article", new[] { "Ecommerce_Cat_ThirdGroupId_FK" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Article", new[] { "Ecommerce_Cat_SubGroupId_FK" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Article", new[] { "Cat_CompanyId_FK", "Code" });
            DropTable("dbo.Tb_Ecommerce_Cat_Article");
        }
    }
}
