namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CellPhoneMinutes : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_RetailCellPhoneMinutes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Operator = c.String(nullable: false, maxLength: 20),
                        Category = c.String(nullable: false, maxLength: 50),
                        TRXTYPE = c.String(nullable: false, maxLength: 10),
                        TRXSUBTYPE = c.String(nullable: false, maxLength: 10),
                        Value = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Description = c.String(maxLength: 255),
                        ValidityInDays = c.Int(nullable: false),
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
            DropForeignKey("dbo.Tb_Cat_RetailCellPhoneMinutes", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_RetailCellPhoneMinutes", new[] { "Cat_CompanyId_FK" });
            DropTable("dbo.Tb_Cat_RetailCellPhoneMinutes");
        }
    }
}
