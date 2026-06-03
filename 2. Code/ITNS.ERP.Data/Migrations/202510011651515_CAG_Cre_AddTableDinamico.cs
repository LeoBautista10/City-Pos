namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_AddTableDinamico : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_Dinamico",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cre_ConvenioId_FK = c.Int(nullable: false),
                        Cre_SocioId_FK = c.Int(nullable: false),
                        PonderacionCliente = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PonderacionCredito = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PonderacionRenovacion = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DiasRestraso = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Convenio", t => t.Cre_ConvenioId_FK)
                .ForeignKey("dbo.Tb_Cre_Socio", t => t.Cre_SocioId_FK)
                .Index(t => t.Cre_ConvenioId_FK)
                .Index(t => t.Cre_SocioId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_Dinamico", "Cre_SocioId_FK", "dbo.Tb_Cre_Socio");
            DropForeignKey("dbo.Tb_Cre_Dinamico", "Cre_ConvenioId_FK", "dbo.Tb_Cre_Convenio");
            DropIndex("dbo.Tb_Cre_Dinamico", new[] { "Cre_SocioId_FK" });
            DropIndex("dbo.Tb_Cre_Dinamico", new[] { "Cre_ConvenioId_FK" });
            DropTable("dbo.Tb_Cre_Dinamico");
        }
    }
}
