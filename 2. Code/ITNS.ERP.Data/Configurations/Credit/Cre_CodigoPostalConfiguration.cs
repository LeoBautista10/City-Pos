using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_CodigoPostalConfiguration : EntityTypeConfiguration<CreCodigoPostal>
    {
        public Cre_CodigoPostalConfiguration() {

            this.ToTable("Tb_Cre_CodigoPostal");

            this.HasKey(m => m.Id);

            this.Property(c => c.CodigoPostal).IsRequired();
            this.Property(c => c.ColoniaId).IsRequired();
            this.Property(c => c.ColoniaNombre).IsRequired().HasMaxLength(500);
            this.Property(c => c.Cat_CityId_FK).IsOptional();
            this.Property(c => c.Cat_StateId_FK).IsOptional();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
