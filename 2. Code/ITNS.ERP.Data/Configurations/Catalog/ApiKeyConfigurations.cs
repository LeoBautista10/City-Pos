using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{ 
    public class ApiKeyConfigurations : EntityTypeConfiguration<ApiKey>
    {
        public ApiKeyConfigurations()
        {
            this.ToTable("Tb_Cat_ApiKey");
            this.HasKey(m => m.Id);
            this.HasIndex(m => m.Key).IsUnique();

            this.HasRequired(a => a.Company)
                 .WithMany(a => a.ApiKey)
                 .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.User)
                .WithMany(a => a.ApiKey)
                .HasForeignKey(a => a.Created_User);

            this.Property(u => u.Description).IsRequired().HasMaxLength(300);
            this.Property(u => u.Key).IsRequired().HasMaxLength(300);
            this.Property(u => u.Active).IsRequired();
            

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
