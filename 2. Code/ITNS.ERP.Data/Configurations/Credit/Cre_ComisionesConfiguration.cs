using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_ComisionesConfiguration : EntityTypeConfiguration<CreComisiones>
    {
        public Cre_ComisionesConfiguration() {

            this.ToTable("Tb_Cre_Comisiones");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Credito)
            .WithMany(c => c.CreComisiones)
            .HasForeignKey(s => s.CreditoId_FK);


            this.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
            this.Property(c => c.Costo).IsRequired().HasPrecision(18, 6);


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
