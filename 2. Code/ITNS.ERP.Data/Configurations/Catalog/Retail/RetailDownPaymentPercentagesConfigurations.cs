using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class RetailDownPaymentPercentagesConfigurations: EntityTypeConfiguration<RetailDownPaymentPercentages>
    {
        public RetailDownPaymentPercentagesConfigurations()
        {
            this.ToTable("Tb_Cat_RetailDownPaymentPercentages");
            this.HasKey(m => m.Cat_GroupId_FK);
            this.Property(u => u.Percentage).IsRequired().HasPrecision(18,2);
            this.Property(u => u.Days).IsRequired();
            this.Property(u => u.Description).IsOptional().HasMaxLength(250);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
