using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class RetailDownPaymentRangesConfigurations: EntityTypeConfiguration<Retail_DownPaymentRanges>
    {
        public RetailDownPaymentRangesConfigurations()
        {
            this.ToTable("Tb_Cat_Retail_DownPaymentRanges");
            this.HasKey(m => m.Id);
            this.HasIndex(a =>new  { a.Min, a.Max}).IsUnique();

            this.HasRequired(m => m.Company)
                .WithMany(m => m.Retail_DownPaymentRanges)
                .HasForeignKey(m => m.Cat_CompanyId_FK);

            this.Property(c => c.Min).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Max).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Active).IsRequired();
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
