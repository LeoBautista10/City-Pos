using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_ProdComisionesConfiguration : EntityTypeConfiguration<CreProdComisiones>
    {
        public Cre_ProdComisionesConfiguration() {

            this.ToTable("Tb_Cre_ProdComisiones");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Producto)
            .WithMany(c => c.Comisiones)
            .HasForeignKey(s => s.ProductoId_FK);

            //this.HasRequired(s => s.Credito)
            //.WithMany(c => c.CreComisionesProducto)
            //.HasForeignKey(s => s.CreditoId_FK);


            this.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
            this.Property(c => c.Costo).IsRequired().HasPrecision(18, 6);

            this.Property(c => c.Activo).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
