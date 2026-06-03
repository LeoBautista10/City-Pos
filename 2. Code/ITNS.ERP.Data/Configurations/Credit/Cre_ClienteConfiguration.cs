using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_ClienteConfiguration : EntityTypeConfiguration<CreCliente>
    {
        public Cre_ClienteConfiguration() {

            this.ToTable("Tb_Cre_Cliente");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Company)
            .WithMany(c => c.ClientesCredito)
            .HasForeignKey(s => s.CompanyId_FK);

            this.HasOptional(m => m.City)
                .WithMany(m => m.CreditCustomer)
                .HasForeignKey(m => m.Cat_CityId_FK);



            this.Property(c => c.Nombre).IsRequired().HasMaxLength(150);
            this.Property(c => c.ApPaterno).IsRequired().HasMaxLength(150);
            this.Property(c => c.ApMaterno).IsOptional().HasMaxLength(150);
            this.Property(c => c.FechaNacimiento).IsRequired();
            this.Property(c => c.DirCalle).IsRequired().HasMaxLength(100);
            this.Property(c => c.DirCiudad).IsRequired().HasMaxLength(100);
            this.Property(c => c.DirCol).IsRequired().HasMaxLength(100);
            this.Property(c => c.DirEstado).IsRequired().HasMaxLength(100);
            this.Property(c => c.Email).IsOptional().HasMaxLength(100);
            this.Property(c => c.Telefono).IsRequired().HasMaxLength(20);
            this.Property(c => c.CURP).IsRequired().HasMaxLength(50);
            this.Property(c => c.INE).IsRequired().HasMaxLength(50);
            this.Property(c => c.RFC).IsOptional().HasMaxLength(15);

            this.Property(c => c.Activo).IsRequired();

            this.Property(c => c.MontoPreAutorizado).IsOptional();
            this.Property(c => c.FechaVigenciaPreautorizado).IsOptional();

            this.Property(c => c.CalificacionBuro).IsOptional();
            this.Property(c => c.FechaConsultaBuro).IsOptional();
            this.Property(c => c.CalifCirculoCredito).IsOptional();
            this.Property(c => c.FechaConsultaCirculoCredito).IsOptional();
            this.Property(c => c.CalifFIS).IsOptional();
            this.Property(c => c.FechaConsultaFIS).IsOptional();
            this.Property(c => c.Genero).IsOptional().HasMaxLength(5);

            // Ponderación
            this.Property(c => c.DinamicoEdadValor).IsOptional();
            this.Property(c => c.DinamicoOcupacionDescripcion).IsOptional();
            this.Property(c => c.DinamicoOcupacionValor).IsOptional();
            this.Property(c => c.DinamicoNivelEducativoDescripcion).IsOptional();
            this.Property(c => c.DinamicoNivelEducativoValor).IsOptional();
            this.Property(c => c.DinamicoIngresoSemanalValor).IsOptional();
            this.Property(c => c.DinamicoAntiguedadLaboralValor).IsOptional();
            this.Property(c => c.DinamicoEstadoCivilDescripcion).IsOptional();
            this.Property(c => c.DinamicoEstadoCivilValor).IsOptional();
            this.Property(c => c.DinamicoGeneroDescripcion).IsOptional();
            this.Property(c => c.DinamicoGeneroValor).IsOptional();
            this.Property(c => c.DinamicoDependientesEconomicosValor).IsOptional();
            this.Property(c => c.DinamicoTipoViviendaDescripcion).IsOptional();
            this.Property(c => c.DinamicoTipoViviendaValor).IsOptional();
            this.Property(c => c.DinamicoContratoLaboralDescripcion).IsOptional();
            this.Property(c => c.DinamicoContratoLaboralValor).IsOptional();
            this.Property(c => c.DinamicoSegundaIdentificacionDescripcion).IsOptional();
            this.Property(c => c.DinamicoSegundaIdentificacionValor).IsOptional();



            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();


        }
    }
}
