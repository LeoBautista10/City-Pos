namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_Cat_FiscalAddress : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_FiscalAddress",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        RFC = c.String(nullable: false, maxLength: 15),
                        LegalName = c.String(maxLength: 300),
                        Cat_CityId_FK = c.Int(),
                        Street = c.String(maxLength: 120),
                        OutdoorNumber = c.String(maxLength: 10),
                        InteriorNumber = c.String(maxLength: 10),
                        ReferenceStreet = c.String(maxLength: 300),
                        Colony = c.String(maxLength: 120),
                        PostalCode = c.String(maxLength: 10),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_City", t => t.Cat_CityId_FK)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => new { t.Cat_CompanyId_FK, t.RFC }, unique: true)
                .Index(t => t.Cat_CityId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_FiscalAddress", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_FiscalAddress", "Cat_CityId_FK", "dbo.Tb_Cat_City");
            DropIndex("dbo.Tb_Cat_FiscalAddress", new[] { "Cat_CityId_FK" });
            DropIndex("dbo.Tb_Cat_FiscalAddress", new[] { "Cat_CompanyId_FK", "RFC" });
            DropTable("dbo.Tb_Cat_FiscalAddress");
        }
    }
}
