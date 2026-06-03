using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_BuroInternoCelularConfiguration : EntityTypeConfiguration<CreBuroInternoCelular>
    {
        public Cre_BuroInternoCelularConfiguration() {

            this.ToTable("Tb_Cre_BuroInternoCelular");

            this.HasKey(m => m.Id);

            this.HasOptional(s => s.Cliente)
            .WithMany(c => c.BuroInternoCelulares)
            .HasForeignKey(s => s.ClienteId_FK);


            this.Property(c => c.Tipo).IsRequired().HasMaxLength(50);
            this.Property(c => c.Marca).IsRequired().HasMaxLength(50);
            this.Property(c => c.Modelo).IsRequired().HasMaxLength(50);
            this.Property(c => c.IMEI1).IsRequired().HasMaxLength(50);
            this.Property(c => c.IMEI2).IsOptional().HasMaxLength(50);

            this.Property(c => c.Ingreso).IsRequired();
            this.Property(c => c.Liberacion).IsOptional();

            this.Property(c => c.TipoBloqueo).IsRequired();
            this.Property(c => c.EstatusBuro).IsRequired();
            this.Property(c => c.UserIngreso).IsRequired();
            this.Property(c => c.ComentarioIngreso).IsRequired().HasMaxLength(100);
            this.Property(c => c.UserLiberacion).IsOptional();
            this.Property(c => c.ComentarioLiberacion).IsOptional().HasMaxLength(100);



            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
