
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class HistoricalTypeMovementConfigurations : EntityTypeConfiguration<HistoricalTypeMovement>
    {
        public HistoricalTypeMovementConfigurations()
        {
            this.ToTable("Tb_Sys_HistoricalTypeMovement");
            this.HasKey(m => m.Id);
            this.Property(m => m.Id).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.None);

            this.Property(m => m.Code).IsRequired().HasMaxLength(3);
            this.Property(m => m.Name).IsRequired().HasMaxLength(120);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
        }
    }
}