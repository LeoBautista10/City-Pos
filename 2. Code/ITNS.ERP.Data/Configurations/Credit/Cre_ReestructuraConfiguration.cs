using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_ReestructuraConfiguration : EntityTypeConfiguration<CreReestructura>
    {
        public Cre_ReestructuraConfiguration() {

            this.ToTable("Tb_Cre_Reestructura");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Credito)
            .WithMany(c => c.CreReestructuras)
            .HasForeignKey(s => s.CreditoId_FK);

            this.Property(c => c.TipoReestructura).IsRequired();

            this.Property(c => c.PlazoOriginal).IsRequired();
            this.Property(c => c.MontoOriginal).IsRequired();
            this.Property(c => c.CapitalOriginal).IsRequired();
            this.Property(c => c.InteresOriginal).IsRequired();

            this.Property(c => c.NuevoPlazo).IsRequired();
            this.Property(c => c.NuevoMonto).IsRequired();
            this.Property(c => c.NuevoCapital).IsRequired();
            this.Property(c => c.NuevoInteres).IsRequired();

            this.Property(c => c.FotoCliente).IsRequired();
            this.Property(c => c.AprobacionFolio).IsRequired();

            this.Property(c => c.FechaRestructura).IsOptional();
            this.Property(c => c.Created_User_Name).IsRequired();
            this.Property(c => c.Modified_User_Name).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();


        }
    }
}
