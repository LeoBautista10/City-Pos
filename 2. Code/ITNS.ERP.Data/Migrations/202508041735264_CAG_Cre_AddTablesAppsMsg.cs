namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_AddTablesAppsMsg : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_AppMsgPopup",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MensajeHeader = c.String(nullable: false, maxLength: 100),
                        MensajeDetalle = c.String(nullable: false),
                        ImgPath = c.String(nullable: false, maxLength: 300),
                        Telefono = c.String(maxLength: 10),
                        CreditoId_FK = c.Int(),
                        Filtro = c.Int(),
                        Activo = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Credito", t => t.CreditoId_FK)
                .Index(t => t.CreditoId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_AppMsgToSend",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CreditoId_FK = c.Int(nullable: false),
                        NombreCliente = c.String(nullable: false, maxLength: 250),
                        Telefono = c.String(nullable: false, maxLength: 10),
                        MensajeHeader = c.String(nullable: false, maxLength: 100),
                        MensajeDetalle = c.String(nullable: false),
                        ImgPath = c.String(nullable: false, maxLength: 300),
                        Estatus = c.Int(nullable: false),
                        FechaEntrega = c.DateTime(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Credito", t => t.CreditoId_FK)
                .Index(t => t.CreditoId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_AppMsgToSend", "CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropForeignKey("dbo.Tb_Cre_AppMsgPopup", "CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropIndex("dbo.Tb_Cre_AppMsgToSend", new[] { "CreditoId_FK" });
            DropIndex("dbo.Tb_Cre_AppMsgPopup", new[] { "CreditoId_FK" });
            DropTable("dbo.Tb_Cre_AppMsgToSend");
            DropTable("dbo.Tb_Cre_AppMsgPopup");
        }
    }
}
