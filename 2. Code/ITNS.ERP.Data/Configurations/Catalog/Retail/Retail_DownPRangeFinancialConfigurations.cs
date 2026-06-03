using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{ 
   public class Retail_DownPRangeFinancialConfigurations: EntityTypeConfiguration<Retail_DownPRangeFinancial>
    {
        public Retail_DownPRangeFinancialConfigurations()
        {
            this.ToTable("Tb_Cat_Retail_DownPRangeFinancial");
            this.HasKey(m => m.Id);

            //this.HasIndex(a =>new { a.Retail_DownPaymentRangesId_FK, a.Financial}).IsUnique();

            this.HasRequired(m => m.Company)
                .WithMany(m => m.Retail_DownPRangeFinancial)
                .HasForeignKey(m => m.Cat_CompanyId_FK);

            this.HasRequired(m => m.Retail_DownPaymentRanges)
                .WithMany(m => m.Retail_DownPRangeFinancial)
                .HasForeignKey(m => m.Retail_DownPaymentRangesId_FK);

            this.Property(c => c.Financial).IsRequired();
            this.Property(c => c.PercentageDiscount).IsOptional().HasPrecision(18,2);
            this.Property(c => c.Coupon).IsOptional().HasPrecision(18, 2);
            this.Property(c => c.Active).IsRequired();
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(u => u.DateStart).IsOptional();
            this.Property(u => u.DateEnd).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
