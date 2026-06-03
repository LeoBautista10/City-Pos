using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_TipoProductoCaracteristicaConfiguration : EntityTypeConfiguration<CreTipoProductoCaracteristica>
    {
        public Cre_TipoProductoCaracteristicaConfiguration() {

            this.ToTable("Tb_Cre_TipoProductoCaracteristica");

            this.HasKey(m => m.Id);


            this.Property(c => c.Nombre).IsRequired().HasMaxLength(25);
            this.Property(c => c.Descripcion).IsRequired().HasMaxLength(50);
            this.Property(c => c.TipoProductoId_FK).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();



        }
    }
}
