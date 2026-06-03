namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_AddTableSTPConciliacion : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_STPConciliacion",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ClaveRastreo = c.String(nullable: false, maxLength: 100),
                        FechaOperacion = c.DateTime(nullable: false),
                        MontoRecibidoTransaccion = c.Decimal(precision: 18, scale: 2),
                        MontoRecibidoConciliacionSTP = c.Decimal(precision: 18, scale: 2),
                        EstatusConciliacion = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_STPHistoricoConsultaConciliacion",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Info = c.String(nullable: false),
                        FechaConsulta = c.DateTime(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Tb_Cre_STPHistoricoConsultaConciliacion");
            DropTable("dbo.Tb_Cre_STPConciliacion");
        }
    }
}
