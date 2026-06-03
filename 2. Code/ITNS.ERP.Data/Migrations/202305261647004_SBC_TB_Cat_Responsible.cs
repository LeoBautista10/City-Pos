namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_TB_Cat_Responsible : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_Responsible_Fixed_Assets",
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
            DropForeignKey("dbo.Tb_Cat_Responsible_Fixed_Assets", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_Responsible_Fixed_Assets", new[] { "Cat_CompanyId_FK", "Code" });
            DropTable("dbo.Tb_Cat_Responsible_Fixed_Assets");
        }
    }
}
