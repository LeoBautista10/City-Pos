namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreCliente_PonderacionCampos : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Cliente", "DinamicoEdadValor", c => c.Int());
            AddColumn("dbo.Tb_Cre_Cliente", "DinamicoOcupacionDescripcion", c => c.String());
            AddColumn("dbo.Tb_Cre_Cliente", "DinamicoOcupacionValor", c => c.Int());
            AddColumn("dbo.Tb_Cre_Cliente", "DinamicoNivelEducativoDescripcion", c => c.String());
            AddColumn("dbo.Tb_Cre_Cliente", "DinamicoNivelEducativoValor", c => c.Int());
            AddColumn("dbo.Tb_Cre_Cliente", "DinamicoIngresoSemanalValor", c => c.Int());
            AddColumn("dbo.Tb_Cre_Cliente", "DinamicoAntiguedadLaboralValor", c => c.Int());
            AddColumn("dbo.Tb_Cre_Cliente", "DinamicoEstadoCivilDescripcion", c => c.String());
            AddColumn("dbo.Tb_Cre_Cliente", "DinamicoEstadoCivilValor", c => c.Int());
            AddColumn("dbo.Tb_Cre_Cliente", "DinamicoGeneroDescripcion", c => c.String());
            AddColumn("dbo.Tb_Cre_Cliente", "DinamicoGeneroValor", c => c.Int());
            AddColumn("dbo.Tb_Cre_Cliente", "DinamicoDependientesEconomicosValor", c => c.Int());
            AddColumn("dbo.Tb_Cre_Cliente", "DinamicoTipoViviendaDescripcion", c => c.String());
            AddColumn("dbo.Tb_Cre_Cliente", "DinamicoTipoViviendaValor", c => c.Int());
            AddColumn("dbo.Tb_Cre_Cliente", "DinamicoContratoLaboralDescripcion", c => c.String());
            AddColumn("dbo.Tb_Cre_Cliente", "DinamicoContratoLaboralValor", c => c.Int());
            AddColumn("dbo.Tb_Cre_Cliente", "DinamicoSegundaIdentificacionDescripcion", c => c.String());
            AddColumn("dbo.Tb_Cre_Cliente", "DinamicoSegundaIdentificacionValor", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Cliente", "DinamicoSegundaIdentificacionValor");
            DropColumn("dbo.Tb_Cre_Cliente", "DinamicoSegundaIdentificacionDescripcion");
            DropColumn("dbo.Tb_Cre_Cliente", "DinamicoContratoLaboralValor");
            DropColumn("dbo.Tb_Cre_Cliente", "DinamicoContratoLaboralDescripcion");
            DropColumn("dbo.Tb_Cre_Cliente", "DinamicoTipoViviendaValor");
            DropColumn("dbo.Tb_Cre_Cliente", "DinamicoTipoViviendaDescripcion");
            DropColumn("dbo.Tb_Cre_Cliente", "DinamicoDependientesEconomicosValor");
            DropColumn("dbo.Tb_Cre_Cliente", "DinamicoGeneroValor");
            DropColumn("dbo.Tb_Cre_Cliente", "DinamicoGeneroDescripcion");
            DropColumn("dbo.Tb_Cre_Cliente", "DinamicoEstadoCivilValor");
            DropColumn("dbo.Tb_Cre_Cliente", "DinamicoEstadoCivilDescripcion");
            DropColumn("dbo.Tb_Cre_Cliente", "DinamicoAntiguedadLaboralValor");
            DropColumn("dbo.Tb_Cre_Cliente", "DinamicoIngresoSemanalValor");
            DropColumn("dbo.Tb_Cre_Cliente", "DinamicoNivelEducativoValor");
            DropColumn("dbo.Tb_Cre_Cliente", "DinamicoNivelEducativoDescripcion");
            DropColumn("dbo.Tb_Cre_Cliente", "DinamicoOcupacionValor");
            DropColumn("dbo.Tb_Cre_Cliente", "DinamicoOcupacionDescripcion");
            DropColumn("dbo.Tb_Cre_Cliente", "DinamicoEdadValor");
        }
    }
}
