using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class RequestQuotationLogConfigurations : EntityTypeConfiguration<RequestQuotationLog>
    {
        public RequestQuotationLogConfigurations()
        {
            this.ToTable("Tb_RQ_RequestQuotationLog");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(c => c.RequestQuotation)
                .WithMany(c => c.RequestQuotationLog)
                .HasForeignKey(c => c.RQ_RequestQuotationId_FK);

            this.HasRequired(c => c.RequestQuotationStatus)
                .WithMany(c => c.RequestQuotationLog)
                .HasForeignKey(c => c.Sys_RequestQuotationStatusId_FK);

            this.HasOptional(c => c.CauseRejection)
                .WithMany(c => c.RequestQuotationLog)
                .HasForeignKey(c => c.Cat_CauseRejectionId_FK);

            this.HasRequired(c => c.User)
                .WithMany(c => c.RequestQuotationLog)
                .HasForeignKey(c => c.Created_User);

            this.Property(m => m.Hours).IsRequired();
            this.Property(m => m.DepartmentReject).IsOptional().HasMaxLength(30);
            this.Property(m => m.Observation).IsOptional().HasMaxLength(250);
            this.Property(m => m.DepartmentReturn).IsOptional().HasMaxLength(30);
            

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired(); 
        }
    }
}