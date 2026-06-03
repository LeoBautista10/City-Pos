using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_ArticuloPrecioConfiguration : EntityTypeConfiguration<CreArticuloPrecio>
    {
        public Cre_ArticuloPrecioConfiguration() {

            this.ToTable("Tb_Cre_ArticuloPrecio");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Articulo)
            .WithMany(c => c.ArticuloPrecio)
            .HasForeignKey(s => s.ArticuloId_FK);

            this.HasRequired(s => s.Socio)
            .WithMany(c => c.CreArticuloPrecios)
            .HasForeignKey(s => s.SocioId_FK);


            this.Property(c => c.Codigo).IsRequired().HasMaxLength(25);

            this.Property(c => c.Precio).IsOptional();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
