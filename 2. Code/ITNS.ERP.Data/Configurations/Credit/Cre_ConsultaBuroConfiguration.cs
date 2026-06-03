using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_ConsultaBuroConfiguration : EntityTypeConfiguration<CreConsultaBuro>
    {
        public Cre_ConsultaBuroConfiguration() {

            this.ToTable("Tb_Cre_ConsultaBuro");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Cliente)
            .WithMany(c => c.ConsultaBuro)
            .HasForeignKey(s => s.ClienteId_FK);


            this.Property(c => c.FechaConsulta).IsRequired();
            this.Property(c => c.FechaFinVigencia).IsRequired();
            this.Property(c => c.Calificacion).IsRequired();
            this.Property(c => c.Activo).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
