using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_ParametrosConfiguration : EntityTypeConfiguration<CreParametros>
    {
        public Cre_ParametrosConfiguration() {

            this.ToTable("Tb_Cre_Parametros");

            this.HasKey(m => m.Id);


            this.Property(c => c.Categoria).IsRequired().HasMaxLength(100);
            this.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
            this.Property(c => c.Descripcion).IsRequired().HasMaxLength(500);
            this.Property(c => c.Tipo).IsRequired().HasMaxLength(25);
            this.Property(c => c.CantidadDecimales).IsRequired();
            this.Property(c => c.Valor).IsRequired();
            this.Property(c => c.ValorMinimo).IsOptional().HasMaxLength(100);
            this.Property(c => c.ValorMaximo).IsOptional().HasMaxLength(100);


            this.Property(c => c.Activo).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();



        }
    }
}
