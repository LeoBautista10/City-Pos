namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_CreSocio_CreInversionista_Wahrehouse_CreSocioOptional : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_Socio",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cre_InversionistaId_Fk = c.Int(nullable: false),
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
                .ForeignKey("dbo.Tb_Cre_Inversionista", t => t.Cre_InversionistaId_Fk)
                .Index(t => t.Cre_InversionistaId_Fk)
                .Index(t => new { t.Cat_CompanyId_FK, t.Code }, unique: true);
            
            CreateTable(
                "dbo.Tb_Cre_Inversionista",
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
            
            AddColumn("dbo.Tb_WHS_Warehouse", "Cre_SocioId_FK", c => c.Int());
            CreateIndex("dbo.Tb_WHS_Warehouse", "Cre_SocioId_FK");
            AddForeignKey("dbo.Tb_WHS_Warehouse", "Cre_SocioId_FK", "dbo.Tb_Cre_Socio", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_WHS_Warehouse", "Cre_SocioId_FK", "dbo.Tb_Cre_Socio");
            DropForeignKey("dbo.Tb_Cre_Socio", "Cre_InversionistaId_Fk", "dbo.Tb_Cre_Inversionista");
            DropForeignKey("dbo.Tb_Cre_Inversionista", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cre_Socio", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cre_Inversionista", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cre_Socio", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cre_Socio", new[] { "Cre_InversionistaId_Fk" });
            DropIndex("dbo.Tb_WHS_Warehouse", new[] { "Cre_SocioId_FK" });
            DropColumn("dbo.Tb_WHS_Warehouse", "Cre_SocioId_FK");
            DropTable("dbo.Tb_Cre_Inversionista");
            DropTable("dbo.Tb_Cre_Socio");
        }
    }
}
