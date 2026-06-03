using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_AccesoriosConfiguration : EntityTypeConfiguration<CreAccesorios>
    {
        public Cre_AccesoriosConfiguration() {

            this.ToTable("Tb_Cre_Accesorios");

            this.HasKey(m => m.Id);


            this.Property(c => c.CostoOriginal).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.PrecioOriginal).IsOptional().HasPrecision(18, 6);



            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
