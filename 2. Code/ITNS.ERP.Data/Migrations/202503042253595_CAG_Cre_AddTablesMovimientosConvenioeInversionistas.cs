namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_AddTablesMovimientosConvenioeInversionistas : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_InversionistaEnConvenio",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cre_ConvenioId_FK = c.Int(nullable: false),
                        Cre_InversionistaId_FK = c.Int(nullable: false),
                        CapitalInversionista = c.Decimal(nullable: false, precision: 18, scale: 6),
                        PorcentajeParticipacion = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Convenio", t => t.Cre_ConvenioId_FK)
                .ForeignKey("dbo.Tb_Cre_Inversionista", t => t.Cre_InversionistaId_FK)
                .Index(t => t.Cre_ConvenioId_FK)
                .Index(t => t.Cre_InversionistaId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_MovimientosCapitalConvenio",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cre_ConvenioId_FK = c.Int(nullable: false),
                        Cre_InversionistaId_FK = c.Int(nullable: false),
                        TipoMovimiento = c.Int(nullable: false),
                        OrigenMovimiento = c.Int(nullable: false),
                        Monto = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Convenio", t => t.Cre_ConvenioId_FK)
                .ForeignKey("dbo.Tb_Cre_Inversionista", t => t.Cre_InversionistaId_FK)
                .Index(t => t.Cre_ConvenioId_FK)
                .Index(t => t.Cre_InversionistaId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_MovimientosCapitalInversionista",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cre_ConvenioId_FK = c.Int(nullable: false),
                        TipoMovimiento = c.Int(nullable: false),
                        OrigenMovimiento = c.Int(nullable: false),
                        Monto = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Convenio", t => t.Cre_ConvenioId_FK)
                .Index(t => t.Cre_ConvenioId_FK);
            
            AddColumn("dbo.Tb_Cre_Convenio", "CapitalTotalConvenio", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_Cre_Convenio", "CapitalDisponibleConvenio", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_Cre_Convenio", "CapitalConvenioFraude", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_Cre_Convenio", "CapitalConvenioEnCreditos", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_MovimientosCapitalInversionista", "Cre_ConvenioId_FK", "dbo.Tb_Cre_Convenio");
            DropForeignKey("dbo.Tb_Cre_InversionistaEnConvenio", "Cre_InversionistaId_FK", "dbo.Tb_Cre_Inversionista");
            DropForeignKey("dbo.Tb_Cre_MovimientosCapitalConvenio", "Cre_InversionistaId_FK", "dbo.Tb_Cre_Inversionista");
            DropForeignKey("dbo.Tb_Cre_MovimientosCapitalConvenio", "Cre_ConvenioId_FK", "dbo.Tb_Cre_Convenio");
            DropForeignKey("dbo.Tb_Cre_InversionistaEnConvenio", "Cre_ConvenioId_FK", "dbo.Tb_Cre_Convenio");
            DropIndex("dbo.Tb_Cre_MovimientosCapitalInversionista", new[] { "Cre_ConvenioId_FK" });
            DropIndex("dbo.Tb_Cre_MovimientosCapitalConvenio", new[] { "Cre_InversionistaId_FK" });
            DropIndex("dbo.Tb_Cre_MovimientosCapitalConvenio", new[] { "Cre_ConvenioId_FK" });
            DropIndex("dbo.Tb_Cre_InversionistaEnConvenio", new[] { "Cre_InversionistaId_FK" });
            DropIndex("dbo.Tb_Cre_InversionistaEnConvenio", new[] { "Cre_ConvenioId_FK" });
            DropColumn("dbo.Tb_Cre_Convenio", "CapitalConvenioEnCreditos");
            DropColumn("dbo.Tb_Cre_Convenio", "CapitalConvenioFraude");
            DropColumn("dbo.Tb_Cre_Convenio", "CapitalDisponibleConvenio");
            DropColumn("dbo.Tb_Cre_Convenio", "CapitalTotalConvenio");
            DropTable("dbo.Tb_Cre_MovimientosCapitalInversionista");
            DropTable("dbo.Tb_Cre_MovimientosCapitalConvenio");
            DropTable("dbo.Tb_Cre_InversionistaEnConvenio");
        }
    }
}
