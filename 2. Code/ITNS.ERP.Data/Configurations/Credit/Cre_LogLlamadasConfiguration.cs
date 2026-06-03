using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_LogLlamadasConfiguration : EntityTypeConfiguration<CreLogLlamadas>
    {
        public Cre_LogLlamadasConfiguration() {

            this.ToTable("Tb_Cre_LogLlamadas");

            this.HasKey(m => m.Id);

            this.HasOptional(s => s.Credito)
            .WithMany(c => c.LogLLamadas)
            .HasForeignKey(s => s.CreditoId_FK);


            this.Property(c => c.CreditoId_FK).IsOptional();
            this.Property(c => c.PersonaContactada).IsRequired().HasMaxLength(200);
            this.Property(c => c.Comentarios).IsRequired().HasMaxLength(500);
            this.Property(c => c.CompromisoPago).IsOptional();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
