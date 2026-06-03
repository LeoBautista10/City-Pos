using ITNS.IRG.Models;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class RequestQuotationParametersWorkForceAndIndirectCostConfigurations : EntityTypeConfiguration<RequestQuotationParametersWorkForceAndIndirectCost>
    {
        public RequestQuotationParametersWorkForceAndIndirectCostConfigurations()
        {
            this.ToTable("Tbl_RequestQuotation_Parameters_WorkForceAndIndirectCost");
            this.HasKey(m => m.MachineId_FK);
             
            this.Property(m => m.MachineHourCost).IsRequired();
            this.Property(m => m.ManHourCost).IsRequired();

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}

