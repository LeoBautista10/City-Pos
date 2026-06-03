namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreEvaluacionHistorico : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_EvaluacionHistorico",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CalificacionBuro = c.Decimal(nullable: false, precision: 18, scale: 2),
                        BuroInternoPersonas = c.Boolean(nullable: false),
                        BuroInternoCelulares = c.Boolean(nullable: false),
                        MontoAutorizado = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ClienteId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Cliente", t => t.ClienteId_FK)
                .Index(t => t.ClienteId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_EvaluacionHistoricoCelular",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DescripcionParametro = c.String(nullable: false),
                        Reduccion = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Calificacion = c.Boolean(nullable: false),
                        EvaluacionHistoricoId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_EvaluacionHistorico", t => t.EvaluacionHistoricoId_FK)
                .Index(t => t.EvaluacionHistoricoId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_EvaluacionHistoricoCelular", "EvaluacionHistoricoId_FK", "dbo.Tb_Cre_EvaluacionHistorico");
            DropForeignKey("dbo.Tb_Cre_EvaluacionHistorico", "ClienteId_FK", "dbo.Tb_Cre_Cliente");
            DropIndex("dbo.Tb_Cre_EvaluacionHistoricoCelular", new[] { "EvaluacionHistoricoId_FK" });
            DropIndex("dbo.Tb_Cre_EvaluacionHistorico", new[] { "ClienteId_FK" });
            DropTable("dbo.Tb_Cre_EvaluacionHistoricoCelular");
            DropTable("dbo.Tb_Cre_EvaluacionHistorico");
        }
    }
}
