using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ANP_EngineeringConfigurations : EntityTypeConfiguration<ANP_Engineering>
    {
        public ANP_EngineeringConfigurations()
        {
            this.ToTable("Tb_ANP_ApprovalNewProducts_Engineering");
            this.HasKey(m => m.Id);

            this.HasRequired(c => c.ANP)
                 .WithMany(c => c.ANP_Engineering)
                 .HasForeignKey(c => c.ANP_ApprovalNewProductsId_FK);

            this.Property(u => u.FolioTooling).IsRequired();
            this.Property(u => u.Observation).IsOptional().HasMaxLength(300);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
