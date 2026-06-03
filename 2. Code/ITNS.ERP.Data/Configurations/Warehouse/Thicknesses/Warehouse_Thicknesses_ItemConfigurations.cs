using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Warehouse_Thicknesses_ItemConfigurations : EntityTypeConfiguration<Warehouse_ThicknessesItem>
    {
        public Warehouse_Thicknesses_ItemConfigurations()
        {
            this.ToTable("Tb_WHS_Warehouse_ThicknessesItem");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Warehouse_Thicknesses)
                .WithMany(a => a.Warehouse_ThicknessesItem)
                .HasForeignKey(a => a.WHS_ThicknessesId_FK);

            this.Property(u => u.Plate).IsRequired();
            this.Property(u => u.Index).IsRequired(); 
            this.Property(u => u.Reading_A).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Reading_B).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Reading_C).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
