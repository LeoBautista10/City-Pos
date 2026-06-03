namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Tb_Cre_Cliente_AddCalifFIS : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Credito", "CirculoCreditoId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cre_Cliente", "CalifCirculoCredito", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_Cliente", "FechaConsultaCirculoCredito", c => c.DateTime());
            AddColumn("dbo.Tb_Cre_Cliente", "CalifFIS", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_Cliente", "FechaConsultaFIS", c => c.DateTime());
            CreateIndex("dbo.Tb_Cre_Credito", "CirculoCreditoId_FK");
            AddForeignKey("dbo.Tb_Cre_Credito", "CirculoCreditoId_FK", "dbo.Tb_Cre_CirculoCredito", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_Credito", "CirculoCreditoId_FK", "dbo.Tb_Cre_CirculoCredito");
            DropIndex("dbo.Tb_Cre_Credito", new[] { "CirculoCreditoId_FK" });
            DropColumn("dbo.Tb_Cre_Cliente", "FechaConsultaFIS");
            DropColumn("dbo.Tb_Cre_Cliente", "CalifFIS");
            DropColumn("dbo.Tb_Cre_Cliente", "FechaConsultaCirculoCredito");
            DropColumn("dbo.Tb_Cre_Cliente", "CalifCirculoCredito");
            DropColumn("dbo.Tb_Cre_Credito", "CirculoCreditoId_FK");
        }
    }
}
