using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
  public  class CellPhoneMinutesConfigurations: EntityTypeConfiguration<CellPhoneMinutes>
    {
        public CellPhoneMinutesConfigurations()
        {
            this.ToTable("Tb_Cat_RetailCellPhoneMinutes");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Company)
                .WithMany(a => a.CellPhoneMinutes)
                .HasForeignKey(a => a.Cat_CompanyId_FK);


            this.Property(u => u.Operator).IsRequired().HasMaxLength(20);
            this.Property(u => u.Category).IsRequired().HasMaxLength(50);
            this.Property(u => u.TRXTYPE).IsRequired().HasMaxLength(10);
            this.Property(u => u.TRXSUBTYPE).IsRequired().HasMaxLength(10);
            this.Property(u => u.Value).IsRequired();
            this.Property(u => u.Amount).IsRequired();
            this.Property(u => u.Description).HasMaxLength(255);
            this.Property(u => u.ValidityInDays).IsRequired();
            this.Property(u => u.Active).IsRequired();
            this.Property(u => u.TAE).IsRequired();
            this.Property(u => u.Sku).IsOptional().HasMaxLength(70);
            this.Property(u => u.Regex).IsOptional().HasMaxLength(255);
            this.Property(u => u.SupplierTAE).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
