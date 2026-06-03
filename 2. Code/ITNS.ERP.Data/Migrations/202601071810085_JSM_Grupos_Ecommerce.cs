namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Grupos_Ecommerce : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Ecommerce_Cat_Group",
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
                "dbo.Tb_Ecommerce_Cat_SubGroup",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ecommerce_Cat_GroupId_FK = c.Int(nullable: false),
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
                .ForeignKey("dbo.Tb_Ecommerce_Cat_Group", t => t.Ecommerce_Cat_GroupId_FK)
                .Index(t => t.Ecommerce_Cat_GroupId_FK)
                .Index(t => new { t.Cat_CompanyId_FK, t.Code }, unique: true);
            
            CreateTable(
                "dbo.Tb_Ecommerce_Cat_ThirdGroup",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ecommerce_Cat_SubGroupId_FK = c.Int(nullable: false),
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
                .ForeignKey("dbo.Tb_Ecommerce_Cat_SubGroup", t => t.Ecommerce_Cat_SubGroupId_FK)
                .Index(t => new { t.Ecommerce_Cat_SubGroupId_FK, t.Code }, unique: true)
                .Index(t => t.Cat_CompanyId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Ecommerce_Cat_ThirdGroup", "Ecommerce_Cat_SubGroupId_FK", "dbo.Tb_Ecommerce_Cat_SubGroup");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_ThirdGroup", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_SubGroup", "Ecommerce_Cat_GroupId_FK", "dbo.Tb_Ecommerce_Cat_Group");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_SubGroup", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Ecommerce_Cat_Group", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Ecommerce_Cat_ThirdGroup", new[] { "Cat_CompanyId_FK" });
            DropIndex("dbo.Tb_Ecommerce_Cat_ThirdGroup", new[] { "Ecommerce_Cat_SubGroupId_FK", "Code" });
            DropIndex("dbo.Tb_Ecommerce_Cat_SubGroup", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Ecommerce_Cat_SubGroup", new[] { "Ecommerce_Cat_GroupId_FK" });
            DropIndex("dbo.Tb_Ecommerce_Cat_Group", new[] { "Cat_CompanyId_FK", "Code" });
            DropTable("dbo.Tb_Ecommerce_Cat_ThirdGroup");
            DropTable("dbo.Tb_Ecommerce_Cat_SubGroup");
            DropTable("dbo.Tb_Ecommerce_Cat_Group");
        }
    }
}
