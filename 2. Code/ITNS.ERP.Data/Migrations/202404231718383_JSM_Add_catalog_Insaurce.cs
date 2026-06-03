namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_catalog_Insaurce : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_Insaurce",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 120),
                        Description = c.String(maxLength: 300),
                        RangePrice1 = c.Decimal(nullable: false, precision: 18, scale: 2),
                        RangePrice2 = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PayYear = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PayMonth = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PayWeek = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Active = c.Boolean(nullable: false),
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
            DropForeignKey("dbo.Tb_Cat_Insaurce", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_Insaurce", new[] { "Cat_CompanyId_FK" });
            DropTable("dbo.Tb_Cat_Insaurce");
        }
    }
}
