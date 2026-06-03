using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_ComprobantesConfiguration : EntityTypeConfiguration<CreComprobantes>
    {
        public Cre_ComprobantesConfiguration() {

            this.ToTable("Tb_Cre_Comprobantes");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Cliente)
            .WithMany(c => c.Comprobantes)
            .HasForeignKey(s => s.ClienteId_FK);


            this.Property(c => c.ImagePath).IsRequired();
            this.Property(c => c.Vigencia).IsRequired();
            this.Property(c => c.FechaEmision).IsOptional();
            this.Property(c => c.Activo).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
