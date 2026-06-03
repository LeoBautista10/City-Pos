namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_APIKey : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_ApiKey",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Description = c.String(nullable: false, maxLength: 300),
                        Key = c.String(nullable: false, maxLength: 300),
                        Active = c.Boolean(nullable: false),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.Key, unique: true)
                .Index(t => t.Cat_CompanyId_FK)
                .Index(t => t.Created_User);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_ApiKey", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Cat_ApiKey", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_ApiKey", new[] { "Created_User" });
            DropIndex("dbo.Tb_Cat_ApiKey", new[] { "Cat_CompanyId_FK" });
            DropIndex("dbo.Tb_Cat_ApiKey", new[] { "Key" });
            DropTable("dbo.Tb_Cat_ApiKey");
        }
    }
}
