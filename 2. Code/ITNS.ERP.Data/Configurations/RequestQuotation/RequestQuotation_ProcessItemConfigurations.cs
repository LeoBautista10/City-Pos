using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class RequestQuotation_ProcessItemConfigurations : EntityTypeConfiguration<RequestQuotationProcessItem>
    {
        public RequestQuotation_ProcessItemConfigurations()
        {
            this.ToTable("Tb_RQ_RequestQuotation_ProcessItem"); 
            this.HasKey(m => m.Id);

            this.HasRequired(c => c.RequestQuotation)
                .WithMany(c => c.RQ_ProcessItem)
                .HasForeignKey(c => c.RQ_RequestQuotationId_FK);

            this.HasRequired(c => c.Machine)
                .WithMany(c => c.RQ_ProcessItem)
                .HasForeignKey(c => c.Cat_MachineId_FK);

            this.HasOptional(c => c.OptionalMachine)
                .WithMany(c => c.RQ_OptionalProcessItem)
                .HasForeignKey(c => c.Cat_OptionalMachineId_FK);

            
            this.Property(m => m.Order).IsRequired();
            this.Property(m => m.Hours).IsOptional();

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}

