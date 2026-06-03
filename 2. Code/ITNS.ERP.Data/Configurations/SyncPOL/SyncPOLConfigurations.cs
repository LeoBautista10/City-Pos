
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class SyncPOLConfigurations : EntityTypeConfiguration<SyncPOL>
    {
        public SyncPOLConfigurations()
        {
            this.ToTable("Tb_Pol_SyncPOL");
            this.HasKey(m => m.Id);

            //this.HasOptional(a => a.Invoice)
            //    .WithMany(a => a.SyncPOL)
            //    .HasForeignKey(a => a.IN_InvoiceId_FK);
           

            this.HasRequired(a => a.PolicyProcessType)
                .WithMany(a => a.SyncPOL)
                .HasForeignKey(a => a.Sys_PolicyProcessTypeId_FK);

            this.HasRequired(a => a.Company)
                .WithMany(a => a.SyncPOL)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.PolicyType)
                .WithMany(a => a.SyncPOL)
                .HasForeignKey(a => a.Cat_PolicyTypeId_FK);

            this.HasRequired(a => a.SyncPOLStatus)
                .WithMany(a => a.SyncPOL)
                .HasForeignKey(a => a.Sys_SyncPOLStatusId_FK);
            
            this.Property(m => m.Folio).IsRequired();
            this.Property(m => m.Status).IsRequired();
            this.Property(m => m.Record_Original_Date).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();


            //this.Property(u => u.IN_InvoiceId_FK).IsOptional();

        }
    }
}