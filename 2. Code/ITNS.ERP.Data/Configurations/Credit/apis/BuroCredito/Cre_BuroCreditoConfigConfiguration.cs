using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_BuroCreditoConfigConfiguration : EntityTypeConfiguration<Cre_BuroCreditoConfig>
    {
        public Cre_BuroCreditoConfigConfiguration() {

            this.ToTable("Tb_Cre_BuroCreditoConfig");

            this.HasKey(m => m.Id);


            this.Property(c => c.Nombre).IsRequired().HasMaxLength(50);
            this.Property(c => c.Valor).IsRequired();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
