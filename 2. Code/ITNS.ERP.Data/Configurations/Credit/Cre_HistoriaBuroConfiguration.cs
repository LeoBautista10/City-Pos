using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_HistoriaBuroConfiguration : EntityTypeConfiguration<CreHstoriaConsultaBuro>
    {
        public Cre_HistoriaBuroConfiguration() {

            this.ToTable("Tb_Cre_HistoriaBuro");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Cliente)
            .WithMany(c => c.HistorialBuro)
            .HasForeignKey(s => s.ClienteId_FK);


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
