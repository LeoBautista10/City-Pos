using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ANPConfigurations : EntityTypeConfiguration<ANP>
    {
        public ANPConfigurations()
        {
            this.ToTable("Tb_ANP_ApprovalNewProducts");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.SampleApplication)
               .WithMany(a => a.ANP)
               .HasForeignKey(a => a.SampleId_FK);

            this.HasRequired(a => a.Customer)
               .WithMany(a => a.ANP)
               .HasForeignKey(a => a.Cat_CustomerId_FK);

            this.HasRequired(a => a.ANPStatus)
               .WithMany(a => a.ANP)
               .HasForeignKey(a => a.Sys_ANPStausId_FK);

            this.HasRequired(a => a.TypeDocumentApproval)
              .WithMany(a => a.ANP)
              .HasForeignKey(a => a.Cat_TypeDocuemntApprovalId_FK);

            this.HasRequired(a => a.User)
              .WithMany(a => a.ANP)
              .HasForeignKey(a => a.Created_User);

            this.HasRequired(a => a.Company)
              .WithMany(a => a.ANP)
              .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.PartNumber).IsOptional().HasMaxLength(300);
            this.Property(u => u.DateApproval).IsRequired();
            this.Property(u => u.ProjectManager).IsRequired();
            this.Property(u => u.Observation).IsOptional().HasMaxLength(300);


            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();


        }
    }
}
