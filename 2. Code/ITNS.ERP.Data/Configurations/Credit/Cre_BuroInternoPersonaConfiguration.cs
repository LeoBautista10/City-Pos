using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_BuroInternoPersonaConfiguration : EntityTypeConfiguration<CreBuroInternoPersona>
    {
        public Cre_BuroInternoPersonaConfiguration() {

            this.ToTable("Tb_Cre_BuroInternoPersona");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Cliente)
            .WithMany(c => c.BuroInternoPersonas)
            .HasForeignKey(s => s.ClienteId_FK);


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
