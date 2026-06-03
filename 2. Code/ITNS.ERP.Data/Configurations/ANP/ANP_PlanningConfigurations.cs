using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ANP_PlanningConfigurations : EntityTypeConfiguration<ANP_Planning>
    {
        public ANP_PlanningConfigurations()
        {
            this.ToTable("Tb_ANP_ApprovalNewProducts_Planning");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.ANP)
               .WithMany(a => a.ANP_Planning)
               .HasForeignKey(a => a.ANP_ApprovalNewProductsId_FK);

            this.Property(u => u.DateScheduled).IsRequired();
            this.Property(u => u.Observation).IsOptional().HasMaxLength(300);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();


        }

    }
}
