namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreCandado : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_Candado",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 100),
                        Descripcion = c.String(nullable: false, maxLength: 500),
                        SistemaOperativo = c.Int(nullable: false),
                        QR = c.Boolean(nullable: false),
                        QRImagen = c.String(),
                        Activo = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Tb_Cre_Dispositivo", "CandadoId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cre_Dispositivo", "CandadoId_FK");
            AddForeignKey("dbo.Tb_Cre_Dispositivo", "CandadoId_FK", "dbo.Tb_Cre_Candado", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_Dispositivo", "CandadoId_FK", "dbo.Tb_Cre_Candado");
            DropIndex("dbo.Tb_Cre_Dispositivo", new[] { "CandadoId_FK" });
            DropColumn("dbo.Tb_Cre_Dispositivo", "CandadoId_FK");
            DropTable("dbo.Tb_Cre_Candado");
        }
    }
}
