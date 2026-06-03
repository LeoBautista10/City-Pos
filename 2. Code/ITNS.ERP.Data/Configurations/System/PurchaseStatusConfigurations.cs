
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PurchaseStatusConfigurations : EntityTypeConfiguration<PurchaseStatus>
    {
        public PurchaseStatusConfigurations()
        {
            this.ToTable("Tb_Sys_PurchaseStatus");
            this.HasKey(m => m.Id);
            this.Property(m => m.Id).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.None);

            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Group).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();;
        }
    }
}