namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Techincal : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sv_Technical",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId_Fk = c.Int(nullable: false),
                        ServieOfficeId_FK = c.Int(nullable: false),
                        CompanyId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.CompanyId_FK)
                .ForeignKey("dbo.Tb_Cat_ServiceOffice", t => t.ServieOfficeId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.UserId_Fk)
                .Index(t => t.UserId_Fk)
                .Index(t => t.ServieOfficeId_FK)
                .Index(t => t.CompanyId_FK);
            
            CreateTable(
                "dbo.Tb_Cat_ServiceOffice",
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
            DropForeignKey("dbo.Tb_Sv_Technical", "UserId_Fk", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Sv_Technical", "ServieOfficeId_FK", "dbo.Tb_Cat_ServiceOffice");
            DropForeignKey("dbo.Tb_Cat_ServiceOffice", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Sv_Technical", "CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_ServiceOffice", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Sv_Technical", new[] { "CompanyId_FK" });
            DropIndex("dbo.Tb_Sv_Technical", new[] { "ServieOfficeId_FK" });
            DropIndex("dbo.Tb_Sv_Technical", new[] { "UserId_Fk" });
            DropTable("dbo.Tb_Cat_ServiceOffice");
            DropTable("dbo.Tb_Sv_Technical");
        }
    }
}
