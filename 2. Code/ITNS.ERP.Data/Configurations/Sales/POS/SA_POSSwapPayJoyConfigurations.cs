using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class SA_POSSwapPayJoyConfigurations: EntityTypeConfiguration<SA_POSSwap>
    {
        public SA_POSSwapPayJoyConfigurations()
        {

            this.ToTable("Tb_SA_POSSwapPayJoy");
            this.HasKey(m => m.SA_POSId_FK);

            this.Property(c => c.TAG).IsOptional().HasMaxLength(250);
            this.Property(c => c.ReasonForReturn).IsOptional().HasMaxLength(300);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }

    }
}
