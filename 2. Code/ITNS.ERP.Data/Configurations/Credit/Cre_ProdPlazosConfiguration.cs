using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_ProdPlazosConfiguration : EntityTypeConfiguration<CreProdPlazos>
    {
        public Cre_ProdPlazosConfiguration() {

            this.ToTable("Tb_Cre_ProdPlazos");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Producto)
            .WithMany(c => c.Plazos)
            .HasForeignKey(s => s.ProductoId_FK);


            this.Property(c => c.SemanasPlazo).IsRequired();
            this.Property(c => c.InteresOrdinarioAnual).IsOptional();

            this.Property(c => c.Activo).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
