namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tables_TipoCandado : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_CandadoActivo",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SistemaOperativo = c.String(nullable: false, maxLength: 100),
                        CreTipoCandadoId_Fk = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_TipoCandado", t => t.CreTipoCandadoId_Fk)
                .Index(t => t.CreTipoCandadoId_Fk);
            
            CreateTable(
                "dbo.Tb_Cre_TipoCandado",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 100),
                        SistemaOperativo = c.Int(nullable: false),
                        QR = c.String(nullable: false),
                        Active = c.Boolean(nullable: false,defaultValue:false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_CandadoActivo", "CreTipoCandadoId_Fk", "dbo.Tb_Cre_TipoCandado");
            DropIndex("dbo.Tb_Cre_CandadoActivo", new[] { "CreTipoCandadoId_Fk" });
            DropTable("dbo.Tb_Cre_TipoCandado");
            DropTable("dbo.Tb_Cre_CandadoActivo");
        }
    }
}
