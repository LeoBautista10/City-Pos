using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_ArticuloSocioConfiguration : EntityTypeConfiguration<CreArticuloSocio>
    {
        public Cre_ArticuloSocioConfiguration() {

            this.ToTable("Tb_Cre_ArticuloSocio");

            this.HasKey(m => m.Id);

            this.Property(c => c.SocioId_FK).IsRequired();
            this.Property(c => c.ArticuloId_FK).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
