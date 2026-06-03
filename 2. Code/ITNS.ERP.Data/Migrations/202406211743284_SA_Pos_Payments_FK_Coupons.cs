namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SA_Pos_Payments_FK_Coupons : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_Coupons",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.Double(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DateStart = c.DateTime(nullable: false),
                        DateEnd = c.DateTime(nullable: false),
                        Used = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => new { t.Code, t.Cat_CompanyId_FK }, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_Coupons", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_SA_Coupons", new[] { "Code", "Cat_CompanyId_FK" });
            DropTable("dbo.Tb_SA_Coupons");
        }
    }
}
