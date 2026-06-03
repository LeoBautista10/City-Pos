using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_ComprobantesRelacionadosConfiguration : EntityTypeConfiguration<CreComprobantesRelacionados>
    {
        public Cre_ComprobantesRelacionadosConfiguration() {

            this.ToTable("Tb_Cre_ComprobantesRelacionados");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Comprobante)
            .WithMany(c => c.ComprobantesRelacionados)
            .HasForeignKey(s => s.ComprobantesId_FK);


            this.Property(c => c.ImagePath).IsRequired().HasMaxLength(500);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
