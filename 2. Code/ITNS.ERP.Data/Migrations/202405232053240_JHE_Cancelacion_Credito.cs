namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_Cancelacion_Credito : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_FoliosAutorizacion",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Tipo = c.Int(nullable: false),
                        FechaAprobacion = c.DateTime(),
                        EstatusAprobacion = c.Int(nullable: false),
                        SolicitudId_FK = c.Int(nullable: false),
                        SolicitanteId_FK = c.Int(nullable: false),
                        AproboId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Admin_User", t => t.AproboId_FK)
                .ForeignKey("dbo.Tb_Cre_CancelacionCredito", t => t.SolicitudId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.SolicitanteId_FK)
                .Index(t => t.SolicitudId_FK)
                .Index(t => t.SolicitanteId_FK)
                .Index(t => t.AproboId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_CancelacionCredito",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        INEFront = c.String(nullable: false, maxLength: 500),
                        INEBack = c.String(nullable: false, maxLength: 500),
                        IMEI = c.String(nullable: false, maxLength: 50),
                        MotivoCancelacion = c.String(nullable: false, maxLength: 500),
                        ComentariosAprobador = c.String(nullable: false, maxLength: 500),
                        CreditoId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                        Credito_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Credito", t => t.Credito_Id)
                .Index(t => t.Credito_Id);
            
            CreateTable(
                "dbo.Tb_Cre_CancelacionFotoCel",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Foto = c.String(nullable: false, maxLength: 500),
                        CancelacionCreditoId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_CancelacionCredito", t => t.CancelacionCreditoId_FK)
                .Index(t => t.CancelacionCreditoId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_FoliosAutorizacion", "SolicitanteId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Cre_FoliosAutorizacion", "SolicitudId_FK", "dbo.Tb_Cre_CancelacionCredito");
            DropForeignKey("dbo.Tb_Cre_CancelacionCredito", "Credito_Id", "dbo.Tb_Cre_Credito");
            DropForeignKey("dbo.Tb_Cre_CancelacionFotoCel", "CancelacionCreditoId_FK", "dbo.Tb_Cre_CancelacionCredito");
            DropForeignKey("dbo.Tb_Cre_FoliosAutorizacion", "AproboId_FK", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_Cre_CancelacionFotoCel", new[] { "CancelacionCreditoId_FK" });
            DropIndex("dbo.Tb_Cre_CancelacionCredito", new[] { "Credito_Id" });
            DropIndex("dbo.Tb_Cre_FoliosAutorizacion", new[] { "AproboId_FK" });
            DropIndex("dbo.Tb_Cre_FoliosAutorizacion", new[] { "SolicitanteId_FK" });
            DropIndex("dbo.Tb_Cre_FoliosAutorizacion", new[] { "SolicitudId_FK" });
            DropTable("dbo.Tb_Cre_CancelacionFotoCel");
            DropTable("dbo.Tb_Cre_CancelacionCredito");
            DropTable("dbo.Tb_Cre_FoliosAutorizacion");
        }
    }
}
