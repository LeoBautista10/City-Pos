using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ANP_LOGConfigurations : EntityTypeConfiguration<ANP_LOG>
    {
        public ANP_LOGConfigurations()
        {
            this.ToTable("Tb_ANP_ApprovalNewProducts_Log");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(c => c.ANP)
               .WithMany(c => c.ANP_LOG)
               .HasForeignKey(c => c.ANP_ApprovalNewProductsId_FK);

            this.HasRequired(c => c.ANPStatus)
              .WithMany(c => c.ANP_LOG)
              .HasForeignKey(c => c.Sys_ANPStausId_FK);


            this.HasRequired(c => c.User)
              .WithMany(c => c.ANP_LOG)
              .HasForeignKey(c => c.Created_User);

            this.HasOptional(c => c.CauseRejection)
               .WithMany(c => c.ANP_LOG)
               .HasForeignKey(c => c.CauseRejectionId_FK);


            this.Property(m => m.Hours).IsRequired();
            this.Property(m => m.DepartmentReject).IsOptional().HasMaxLength(30);
            this.Property(m => m.Observation).IsOptional().HasMaxLength(250);
            this.Property(m => m.DepartmentReturn).IsOptional().HasMaxLength(30);

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();


        }
    }
}
