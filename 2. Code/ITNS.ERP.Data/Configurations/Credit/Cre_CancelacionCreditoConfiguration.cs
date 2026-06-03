using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_CancelacionCreditoConfiguration : EntityTypeConfiguration<CreCancelacionCredito>
    {
        public Cre_CancelacionCreditoConfiguration() {

            this.ToTable("Tb_Cre_CancelacionCredito");

            this.HasKey(m => m.Id);

            this.Property(c => c.ComentariosAprobador).IsOptional().HasMaxLength(500);
            this.Property(c => c.MotivoCancelacion).IsRequired().HasMaxLength(500);
            this.Property(c => c.IMEI).IsRequired().HasMaxLength(50);
            this.Property(c => c.INEBack).IsRequired().HasMaxLength(500);
            this.Property(c => c.INEFront).IsRequired().HasMaxLength(500);
            this.Property(c => c.Selfie).IsOptional().HasMaxLength(500);
            this.Property(c => c.DatosAdicionales).IsOptional().HasMaxLength(4000);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();



        }
    }
}
