using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ProductionData_HistoryConfigurations : EntityTypeConfiguration<ProductionData_History>
    {
        public ProductionData_HistoryConfigurations()
        {
            this.ToTable("Tb_Prd_ProductionData_History");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.ProductionData)
                .WithMany(c => c.ProductionData_History)
                .HasForeignKey(c => c.Prd_ProductionDataId_FK);

            this.HasRequired(s => s.User_Created)
                .WithMany(c => c.ProductionData_History_Created)
                .HasForeignKey(c => c.Created_User);

            this.HasOptional(s => s.User_Modified)
                .WithMany(c => c.ProductionData_History_Modified)
                .HasForeignKey(c => c.Modified_User);

            this.Property(m => m.Project).IsRequired().HasMaxLength(120);
            this.Property(m => m.MonthlyAmount).IsRequired();
            this.Property(m => m.Seller).IsRequired().HasMaxLength(300);
           
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
