namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_tb_CostCenter : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_CostCenter",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_DepartamentId_FK = c.Int(nullable: false),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
                        Name = c.String(nullable: false, maxLength: 120),
                        Description = c.String(maxLength: 250),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Cat_Department", t => t.Cat_DepartamentId_FK)
                .Index(t => t.Cat_DepartamentId_FK)
                .Index(t => new { t.Cat_CompanyId_FK, t.Code }, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_CostCenter", "Cat_DepartamentId_FK", "dbo.Tb_Cat_Department");
            DropForeignKey("dbo.Tb_Cat_CostCenter", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_CostCenter", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_CostCenter", new[] { "Cat_DepartamentId_FK" });
            DropTable("dbo.Tb_Cat_CostCenter");
        }
    }
}
