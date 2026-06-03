using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    class Retail_DownPRangeFinancialModelsConfigurations : EntityTypeConfiguration<Retail_DownPRangeFinancialModels>
    {
        public Retail_DownPRangeFinancialModelsConfigurations()
        {
            this.ToTable("Tb_Cat_Retail_DownPaymentRangesFinancialModels");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.Retail_DownPRangeFinancial)
                .WithMany(a => a.Retail_DownPRangeFinancialModels)
                .HasForeignKey(a => a.Cat_Retail_DownPRangeFinancialId_FK);

            this.HasRequired(a => a.Model)
                .WithMany(a => a.Retail_DownPRangeFinancialModels)
                .HasForeignKey(a => a.Cat_ModelId_FK);



           


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
