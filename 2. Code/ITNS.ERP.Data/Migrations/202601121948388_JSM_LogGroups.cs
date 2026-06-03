namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_LogGroups : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Ecommerce_GroupLog",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        GroupId = c.Int(nullable: false),
                        CodeOriginal = c.String(maxLength: 20),
                        NameOriginal = c.String(maxLength: 120),
                        CodeActual = c.String(maxLength: 20),
                        NameActual = c.Int(nullable: false),
                        Group = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => t.Cat_CompanyId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Ecommerce_GroupLog", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Ecommerce_GroupLog", new[] { "Cat_CompanyId_FK" });
            DropTable("dbo.Tb_Ecommerce_GroupLog");
        }
    }
}
