using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class CompanyDevicesConfigurations : EntityTypeConfiguration<CompanyDevices>
    {
        public CompanyDevicesConfigurations()
        {
            this.ToTable("Tb_Cat_CompanyDevices");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.Company)
                .WithMany(a => a.CompanyDevices)
                .HasForeignKey(a => a.CompanyId_FK);
             
            this.HasOptional(a => a.Bank)
                .WithMany(a => a.CompanyDevices)
                .HasForeignKey(a => a.Bk_BankId_FK);


            this.HasOptional(a => a.TypeDevices)
                .WithMany(a => a.CompanyDevices)
                .HasForeignKey(a => a.TypeDevicesId_FK);

            this.HasIndex(m => m.Code).IsUnique();

            this.Property(u => u.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Active).IsRequired();
            this.Property(u => u.IsItInputOrOutput).IsRequired();
            this.Property(u => u.Description).IsRequired().HasMaxLength(250);
            this.Property(u => u.Serial).IsRequired().HasMaxLength(120);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
