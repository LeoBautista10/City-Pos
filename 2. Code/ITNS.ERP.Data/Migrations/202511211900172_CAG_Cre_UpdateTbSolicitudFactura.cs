namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_UpdateTbSolicitudFactura : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Cre_ConektaTarjetaReferencias", newName: "Tb_Cre_ConektaTarjetaReferencias");
            DropIndex("dbo.Tb_Cre_ConektaTarjetaReferencias", new[] { "Credito_Id" });
            DropColumn("dbo.Tb_Cre_ConektaTarjetaReferencias", "CreditoId_FK");
            RenameColumn(table: "dbo.Tb_Cre_ConektaTarjetaReferencias", name: "Credito_Id", newName: "CreditoId_FK");
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "UUIDRefFactura", c => c.String(maxLength: 100));
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "CreditoId", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_ConektaTarjetaReferencias", "Referencia", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.Tb_Cre_ConektaTarjetaReferencias", "CustomerId", c => c.String(nullable: false));
            AlterColumn("dbo.Tb_Cre_ConektaTarjetaReferencias", "CreditoId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cre_ConektaTarjetaReferencias", "CreditoId_FK");
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "IdBanco");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "IdBanco", c => c.Int(nullable: false));
            DropIndex("dbo.Tb_Cre_ConektaTarjetaReferencias", new[] { "CreditoId_FK" });
            AlterColumn("dbo.Tb_Cre_ConektaTarjetaReferencias", "CreditoId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Cre_ConektaTarjetaReferencias", "CustomerId", c => c.String());
            AlterColumn("dbo.Tb_Cre_ConektaTarjetaReferencias", "Referencia", c => c.String());
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "CreditoId");
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "UUIDRefFactura");
            RenameColumn(table: "dbo.Tb_Cre_ConektaTarjetaReferencias", name: "CreditoId_FK", newName: "Credito_Id");
            AddColumn("dbo.Tb_Cre_ConektaTarjetaReferencias", "CreditoId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cre_ConektaTarjetaReferencias", "Credito_Id");
            RenameTable(name: "dbo.Tb_Cre_ConektaTarjetaReferencias", newName: "Cre_ConektaTarjetaReferencias");
        }
    }
}
