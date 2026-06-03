namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class tb_company_devices : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_CompanyDevices",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CompanyId_FK = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 120),
                        Code = c.String(nullable: false, maxLength: 20),
                        IsItInputOrOutput = c.Boolean(nullable: false),
                        Description = c.String(nullable: false, maxLength: 250),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.CompanyId_FK)
                .Index(t => t.CompanyId_FK)
                .Index(t => t.Code, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_CompanyDevices", "CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_CompanyDevices", new[] { "Code" });
            DropIndex("dbo.Tb_Cat_CompanyDevices", new[] { "CompanyId_FK" });
            DropTable("dbo.Tb_Cat_CompanyDevices");
        }
    }
}
