using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_TipoProductoConfiguration : EntityTypeConfiguration<CreTipoProducto>
    {
        public Cre_TipoProductoConfiguration() {

            this.ToTable("Tb_Cre_TipoProducto");

            this.HasKey(m => m.Id);


            this.Property(c => c.Codigo).IsRequired().HasMaxLength(25);
            this.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
            this.Property(c => c.Descripcion).IsRequired().HasMaxLength(255);
            this.Property(c => c.Activo).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();



        }
    }
}
