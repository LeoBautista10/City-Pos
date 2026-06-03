namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BMH_Tb_Cat_TypeFile : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_TypeFile",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SendEmail = c.Boolean(nullable: false),
                        Emails = c.String(maxLength: 1000),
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
                .Index(t => new { t.Cat_CompanyId_FK, t.Name, t.Code }, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_TypeFile", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_TypeFile", new[] { "Cat_CompanyId_FK", "Name", "Code" });
            DropTable("dbo.Tb_Cat_TypeFile");
        }
    }
}
