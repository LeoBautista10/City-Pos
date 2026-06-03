namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_TbCre_AjusteLimitCirculoCredit : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_CirculoCreditoConsulta", "NombreOtorgante", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoConsulta", "TelefonoOtorgante", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoConsulta", "TipoCredito", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "NombreOtorgante", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "CuentaActual", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "PagoActual", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "HistoricoPagos", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "NombreEmpresa", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "Direccion", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "ColoniaPoblacion", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "DelegacionMunicipio", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "Ciudad", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "Estado", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "CP", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "NumeroTelefono", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "Extension", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "Fax", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "Puesto", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoDomicilios", "Direccion", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoDomicilios", "ColoniaPoblacion", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoDomicilios", "DelegacionMunicipio", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoDomicilios", "Ciudad", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoDomicilios", "Estado", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoDomicilios", "CP", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoDomicilios", "NumeroTelefono", c => c.String());
            AlterColumn("dbo.Tb_Cre_CirculoCreditoConfig", "Nombre", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_CirculoCreditoConfig", "Nombre", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoDomicilios", "NumeroTelefono", c => c.String(maxLength: 15));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoDomicilios", "CP", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoDomicilios", "Estado", c => c.String(maxLength: 30));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoDomicilios", "Ciudad", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoDomicilios", "DelegacionMunicipio", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoDomicilios", "ColoniaPoblacion", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoDomicilios", "Direccion", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "Puesto", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "Fax", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "Extension", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "NumeroTelefono", c => c.String(maxLength: 15));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "CP", c => c.String(maxLength: 10));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "Estado", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "Ciudad", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "DelegacionMunicipio", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "ColoniaPoblacion", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "Direccion", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoEmpleos", "NombreEmpresa", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "HistoricoPagos", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "PagoActual", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "CuentaActual", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoCreditos", "NombreOtorgante", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoConsulta", "TipoCredito", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoConsulta", "TelefonoOtorgante", c => c.String(maxLength: 15));
            AlterColumn("dbo.Tb_Cre_CirculoCreditoConsulta", "NombreOtorgante", c => c.String(maxLength: 100));
        }
    }
}
