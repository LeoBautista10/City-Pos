using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_OrdenDePagoConfiguration : EntityTypeConfiguration<CreOrdenDePago>
    {
        public Cre_OrdenDePagoConfiguration() {

            this.ToTable("Tb_Cre_OrdenDePago");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Credito)
            .WithMany(c => c.OrdenesDePago)
            .HasForeignKey(s => s.CreditoId_FK);

            this.Property(c => c.FechaVencim).IsRequired();
            this.Property(c => c.Monto).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.CanalPago).IsRequired();
            this.Property(c => c.NumeroOrden).IsOptional().HasMaxLength(100);
            this.Property(c => c.Referencia).IsOptional().HasMaxLength(100);
            this.Property(c => c.OxxoPayCustomerId).IsOptional().HasMaxLength(100);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();




        }
    }
}
