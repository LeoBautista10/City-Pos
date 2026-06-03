using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class CouponsConfigurations: EntityTypeConfiguration<Model.Coupons>
    {
        public CouponsConfigurations()
        {
            this.ToTable("Tb_SA_Coupons");
            this.HasKey(m => m.Id);

            this.HasIndex(m => new { m.Code, m.Cat_CompanyId_FK }).IsUnique();
            this.HasIndex(a => new { a.CustomerPhoneNumber, a.OnlyValidForSaleWithFinancial, a.Created_Date }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Coupons)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasOptional(a => a.SA_POS)
                .WithMany(a => a.Coupons)
                .HasForeignKey(a => a.SA_POS_OririginId_FK);

            this.HasOptional(a => a.Warehouse)
                .WithMany(a => a.Coupons)
                .HasForeignKey(a => a.WHS_WarehouseId_FK);


            this.HasRequired(a => a.User)
                .WithMany(a => a.Coupons)
                .HasForeignKey(a => a.Created_User);

            this.Property(c => c.Code).IsRequired();
            this.Property(c => c.Amount).IsRequired().HasPrecision(18, 2);
            this.Property(c => c.AmountPercentage).IsRequired().HasPrecision(18, 2);
            this.Property(c => c.DateStart).IsRequired();
            this.Property(c => c.DateEnd).IsRequired();
            this.Property(c => c.Used).IsRequired();
            this.Property(c => c.Discount).IsRequired();
            this.Property(c => c.Percentage).IsRequired();

            this.Property(c => c.OnlyValidForSaleWithFinancial).IsOptional();
            this.Property(c => c.CustomerPhoneNumber).IsOptional().HasMaxLength(10);

            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}
