namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Police_Diario : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_Pol_Diario",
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
            
            AddColumn("dbo.Tb_Bk_Transaction", "Pol_DiarioId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "PoliciesDiario", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "Pol_diarioId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Bk_Transaction", "Pol_DiarioId_FK");
            CreateIndex("dbo.Tb_Cat_CompanySystemAlteration", "Pol_diarioId_FK");
            AddForeignKey("dbo.Tb_Cat_CompanySystemAlteration", "Pol_diarioId_FK", "dbo.Tb_Cat_Pol_Diario", "Id");
            AddForeignKey("dbo.Tb_Bk_Transaction", "Pol_DiarioId_FK", "dbo.Tb_Cat_Pol_Diario", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Bk_Transaction", "Pol_DiarioId_FK", "dbo.Tb_Cat_Pol_Diario");
            DropForeignKey("dbo.Tb_Cat_CompanySystemAlteration", "Pol_diarioId_FK", "dbo.Tb_Cat_Pol_Diario");
            DropForeignKey("dbo.Tb_Cat_Pol_Diario", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_Pol_Diario", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_CompanySystemAlteration", new[] { "Pol_diarioId_FK" });
            DropIndex("dbo.Tb_Bk_Transaction", new[] { "Pol_DiarioId_FK" });
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "Pol_diarioId_FK");
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "PoliciesDiario");
            DropColumn("dbo.Tb_Bk_Transaction", "Pol_DiarioId_FK");
            DropTable("dbo.Tb_Cat_Pol_Diario");
        }
    }
}
