namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreEvaluacionHistorico_CirculoCredito_Cliente : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Credito", "PagoAdicional", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "CirculoCreditoId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "DirCalle", c => c.String(maxLength: 100));
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "DirCol", c => c.String(maxLength: 100));
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "DirCiudad", c => c.String(maxLength: 100));
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "DirEstado", c => c.String(maxLength: 100));
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "NumeroExterior", c => c.String(maxLength: 25));
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "NumeroInterior", c => c.String(maxLength: 25));
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "CalleReferencia", c => c.String(maxLength: 100));
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "CodigoPostal", c => c.String(maxLength: 5));
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "EvalBuro", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "EvalCirculoCredito", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "ClienteNombre", c => c.String());
            AddColumn("dbo.Tb_Cre_EvaluacionHistorico", "CirculoCredito_Id", c => c.Int());
            CreateIndex("dbo.Tb_Cre_EvaluacionHistorico", "CirculoCredito_Id");
            AddForeignKey("dbo.Tb_Cre_EvaluacionHistorico", "CirculoCredito_Id", "dbo.Tb_Cre_CirculoCredito", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_EvaluacionHistorico", "CirculoCredito_Id", "dbo.Tb_Cre_CirculoCredito");
            DropIndex("dbo.Tb_Cre_EvaluacionHistorico", new[] { "CirculoCredito_Id" });
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "CirculoCredito_Id");
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "ClienteNombre");
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "EvalCirculoCredito");
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "EvalBuro");
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "CodigoPostal");
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "CalleReferencia");
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "NumeroInterior");
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "NumeroExterior");
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "DirEstado");
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "DirCiudad");
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "DirCol");
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "DirCalle");
            DropColumn("dbo.Tb_Cre_EvaluacionHistorico", "CirculoCreditoId_FK");
            DropColumn("dbo.Tb_Cre_Credito", "PagoAdicional");
        }
    }
}
