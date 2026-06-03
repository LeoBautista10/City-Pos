using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Catalog
{
    public class InsaurceConfigurations : EntityTypeConfiguration<Insaurce>
    {
        public InsaurceConfigurations()
        {
            this.ToTable("Tb_Cat_Insaurce");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.Company)
                .WithMany(a => a.Insaurce)
                .HasForeignKey(a => a.Cat_CompanyId_FK);


            this.Property(c => c.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(c => c.Active).IsRequired();

            this.Property(c => c.RangePrice1).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.RangePrice2).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.PayYear).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.PayMonth).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.PayWeek).IsRequired().HasPrecision(18, 6);


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
