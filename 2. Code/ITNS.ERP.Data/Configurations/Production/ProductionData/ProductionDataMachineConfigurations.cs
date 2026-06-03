using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ProductionDataMachineConfigurations : EntityTypeConfiguration<ProductionDataMachine>
    {
        public ProductionDataMachineConfigurations()
        {
            this.ToTable("Tb_Prd_ProductionDataMachine");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.ProductionData)
                .WithMany(c => c.ProductionDataMachine)
                .HasForeignKey(c => c.Prd_ProductionDataId_FK);

            this.HasRequired(s => s.Machine)
                .WithMany(c => c.ProductionData_Machine)
                .HasForeignKey(c => c.Cat_MachineId_FK);

            this.HasOptional(s => s.OptionalMachine)
                .WithMany(c => c.ProductionData_OptionalMachine)
                .HasForeignKey(c => c.Cat_OptionalMachineId_FK);

            this.Property(c => c.Hours).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Order).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
