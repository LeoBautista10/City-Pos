using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
   public class SAT_UseCFDIConfigurations : EntityTypeConfiguration<SAT_UseCFDI>
    {
        public SAT_UseCFDIConfigurations()
        {
            this.ToTable("Tb_Sys_SAT_UseCFDI");
            this.HasKey(m => m.Id);
            this.HasIndex(m => m.Code).IsUnique();

            this.Property(u => u.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Description).IsRequired().HasMaxLength(120);
            this.Property(m => m.Fisica).IsRequired();
            this.Property(m => m.Moral).IsRequired();
            this.Property(m => m.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
