using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Warehouse_Thicknesses_ConstantsForChartConfigurations : EntityTypeConfiguration<Warehouse_Thicknesses_ConstantsForChart>
    {
        public Warehouse_Thicknesses_ConstantsForChartConfigurations()
        {
            this.ToTable("Tb_WHS_Warehouse_Thicknesses_ConstantsForChart");
            this.HasKey(m => m.Id);
            this.HasIndex(m => m.Number).IsUnique();

            this.Property(u => u.Number).IsRequired();
            this.Property(u => u.Constants).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
