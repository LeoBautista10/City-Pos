using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_ContratosConfiguration : EntityTypeConfiguration<CreContratos>
    {
        public Cre_ContratosConfiguration() {

            this.ToTable("Tb_Cre_Contratos");

            this.HasKey(m => m.Id);

            this.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
            this.Property(c => c.FilePath).IsRequired().HasMaxLength(500);
            this.Property(c => c.Activo).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
