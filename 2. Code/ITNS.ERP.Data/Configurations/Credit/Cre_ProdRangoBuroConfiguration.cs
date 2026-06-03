using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_ProdRangoBuroConfiguration : EntityTypeConfiguration<CreRangoBuro>
    {
        public Cre_ProdRangoBuroConfiguration() {

            this.ToTable("Tb_Cre_ProdRangoBuro");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Producto)
            .WithMany(c => c.RangoBuro)
            .HasForeignKey(s => s.ProductoId_FK);


            this.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
            this.Property(c => c.CalifMin).IsRequired();
            this.Property(c => c.CalifMax).IsRequired();
            this.Property(c => c.MaxCredito).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Profit).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Interest).IsRequired().HasPrecision(18, 6);



            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
