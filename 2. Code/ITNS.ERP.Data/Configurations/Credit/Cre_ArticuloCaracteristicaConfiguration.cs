using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_ArticuloCaracteristicaConfiguration : EntityTypeConfiguration<CreArticuloCaracteristica>
    {
        public Cre_ArticuloCaracteristicaConfiguration() {

            this.ToTable("Tb_Cre_ArticuloCaracteristica");

            this.HasKey(m => m.Id);


            this.Property(c => c.ArticuloId_FK).IsRequired();
            this.Property(c => c.Valor).IsRequired().HasMaxLength(50);
            this.Property(c => c.TipoProductoCaracteristicaId_FK).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();



        }
    }
}
