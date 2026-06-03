using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class Retail_DownPRangeFinancialWhsConfigurations: EntityTypeConfiguration<Retail_DownPRangeFinancialWhs>
    {
        public Retail_DownPRangeFinancialWhsConfigurations()
        {
            this.ToTable("Tb_Cat_Retail_DownPaymentRangesFinancialWHS");
            this.HasKey(m => m.Id);

            this.HasRequired(m => m.Retail_DownPRangeFinancial)
                .WithMany(m => m.Retail_DownPRangeFinancialWhs)
                .HasForeignKey(m => m.Cat_Retail_DownPRangeFinancialId_FK);

            this.HasRequired(m => m.Warehouse)
                .WithMany(m => m.Retail_DownPRangeFinancialWhs)
                .HasForeignKey(m => m.WHS_WarehouseId_FK);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
