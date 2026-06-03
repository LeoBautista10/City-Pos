namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_Cat_Parameters_LessPago : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_Parameters_LessPago",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        PercentageBySale = c.Decimal(nullable: false, precision: 18, scale: 6),
                        PadlockValue = c.Decimal(nullable: false, precision: 18, scale: 6),
                        OtherValue = c.Decimal(nullable: false, precision: 18, scale: 6),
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
            DropForeignKey("dbo.Tb_Cat_Parameters_LessPago", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_Parameters_LessPago", new[] { "Cat_CompanyId_FK" });
            DropTable("dbo.Tb_Cat_Parameters_LessPago");
        }
    }
}
