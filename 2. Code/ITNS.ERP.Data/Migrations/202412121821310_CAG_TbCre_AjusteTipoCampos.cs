namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_TbCre_AjusteTipoCampos : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_CirculoCreditoConsulta", "ImporteCredito", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "MontoPagar", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "CreditoMaximo", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "SaldoActual", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "LimiteCredito", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "SaldoVencido", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "PeorAtraso", c => c.Int());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "SaldoVencidoPeorAtraso", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "SalarioMensual", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_Cre_BirdConfig", "Valor", c => c.String(nullable: false));
            AlterColumn("dbo.Tb_Cre_BuroCreditoConfig", "Valor", c => c.String(nullable: false));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoConfig", "Valor", c => c.String(nullable: false));
            AlterColumn("dbo.Tb_Cre_ConektaConfig", "Valor", c => c.String(nullable: false));
            AlterColumn("dbo.Tb_Cre_MoffinConfig", "Valor", c => c.String(nullable: false));
            AlterColumn("dbo.Tb_Cre_SMSMasivosConfig", "Valor", c => c.String(nullable: false));
            AlterColumn("dbo.Tb_Cre_STPConfig", "Valor", c => c.String(nullable: false));
            AlterColumn("dbo.Tb_Cre_STPSolicitudes", "IdSTP", c => c.Int());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_STPSolicitudes", "IdSTP", c => c.Single());
            AlterColumn("dbo.Tb_Cre_STPConfig", "Valor", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.Tb_Cre_SMSMasivosConfig", "Valor", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.Tb_Cre_MoffinConfig", "Valor", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.Tb_Cre_ConektaConfig", "Valor", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoConfig", "Valor", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.Tb_Cre_BuroCreditoConfig", "Valor", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.Tb_Cre_BirdConfig", "Valor", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "SalarioMensual", c => c.Single());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "SaldoVencidoPeorAtraso", c => c.Single());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "PeorAtraso", c => c.Single());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "SaldoVencido", c => c.Single());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "LimiteCredito", c => c.Single());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "SaldoActual", c => c.Single());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "CreditoMaximo", c => c.Single());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "MontoPagar", c => c.Single());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoConsulta", "ImporteCredito", c => c.Single());
        }
    }
}
