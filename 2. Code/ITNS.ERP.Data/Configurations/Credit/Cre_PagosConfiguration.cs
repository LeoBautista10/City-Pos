using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_PagosConfiguration : EntityTypeConfiguration<CrePagos>
    {
        public Cre_PagosConfiguration() {

            this.ToTable("Tb_Cre_Pagos");

            this.HasKey(m => m.Id);


            this.HasRequired(s => s.Credito)
            .WithMany(c => c.Pagos)
            .HasForeignKey(s => s.CreditoId_FK);

            this.Property(c => c.FechaPago).IsRequired();
            this.Property(c => c.MontoPago).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.CanalPago).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();




        }
    }
}
