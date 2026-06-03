using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_ProductoConfiguration : EntityTypeConfiguration<CreProducto>
    {
        public Cre_ProductoConfiguration() {

            this.ToTable("Tb_Cre_Producto");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Company)
            .WithMany(c => c.ProductosCredito)
            .HasForeignKey(s => s.CompanyId_FK);

            this.Property(c => c.NombreProducto).IsRequired().HasMaxLength(100);
            this.Property(c => c.DescripcionProducto).IsRequired().HasMaxLength(500);
            this.Property(c => c.MontoMaximoCredito).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Enganche).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.InteresOrdinarioAnual).IsRequired().HasPrecision(18, 6);

            this.Property(c => c.DiasFraude).IsRequired();
            this.Property(c => c.DiasGracia).IsRequired();
            this.Property(c => c.DiasCancelacion).IsOptional();
            this.Property(c => c.DiasAceptacionSwap).IsOptional();
            this.Property(c => c.DiasDevolucion).IsOptional();
            this.Property(c => c.MaxMontoPago).IsOptional();
            this.Property(c => c.Origen).IsOptional();

            this.Property(c => c.ReactivacionLinea).IsRequired().HasPrecision(18, 6);

            this.Property(c => c.Activo).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();





        }
    }
}
