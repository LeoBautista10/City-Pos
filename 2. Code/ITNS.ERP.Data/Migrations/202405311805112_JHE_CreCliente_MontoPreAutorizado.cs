namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreCliente_MontoPreAutorizado : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cre_BuroInternoCelular", new[] { "ClienteId_FK" });
            AddColumn("dbo.Tb_Cre_Cliente", "MontoPreAutorizado", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_Cliente", "FechaVigenciaPreautorizado", c => c.DateTime());
            AlterColumn("dbo.Tb_Cre_BuroInternoCelular", "ClienteId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cre_BuroInternoCelular", "ClienteId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Cre_BuroInternoCelular", new[] { "ClienteId_FK" });
            AlterColumn("dbo.Tb_Cre_BuroInternoCelular", "ClienteId_FK", c => c.Int(nullable: false));
            DropColumn("dbo.Tb_Cre_Cliente", "FechaVigenciaPreautorizado");
            DropColumn("dbo.Tb_Cre_Cliente", "MontoPreAutorizado");
            CreateIndex("dbo.Tb_Cre_BuroInternoCelular", "ClienteId_FK");
        }
    }
}
