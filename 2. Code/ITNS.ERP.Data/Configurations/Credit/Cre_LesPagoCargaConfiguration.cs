using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_LesPagoCargaConfiguration : EntityTypeConfiguration<CreLesPagoCarga>
    {
        public Cre_LesPagoCargaConfiguration() {

            this.ToTable("Tb_Cre_LesPagoCarga");

            this.HasKey(m => m.Id);

            this.Property(c => c.Activo).IsRequired();
            this.Property(c => c.Estatus).IsRequired();
            this.Property(c => c.RegistrosTotales).IsRequired();
            this.Property(c => c.TipoOperacion).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();


        }
    }
}
