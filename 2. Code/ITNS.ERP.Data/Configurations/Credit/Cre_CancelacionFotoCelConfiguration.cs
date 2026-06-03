using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_CancelacionFotoCelConfiguration : EntityTypeConfiguration<CreCancelacionFotoCel>
    {
        public Cre_CancelacionFotoCelConfiguration() {

            this.ToTable("Tb_Cre_CancelacionFotoCel");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.CancelacionCredito)
            .WithMany(c => c.CancelacionFotosCel)
            .HasForeignKey(s => s.CancelacionCreditoId_FK);


            this.Property(c => c.Foto).IsRequired().HasMaxLength(500);


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
