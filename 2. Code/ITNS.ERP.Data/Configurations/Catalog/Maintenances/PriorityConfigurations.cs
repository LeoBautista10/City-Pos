using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class PriorityConfigurations : EntityTypeConfiguration<Priority>
    {
        public PriorityConfigurations()
        {
            this.ToTable("Tb_Cat_Priority");
            this.HasKey(m => m.Id);

            this.HasRequired(m => m.Company)
                .WithMany(m => m.Priority)
                .HasForeignKey(m => m.Cat_CompanyId_FK);


            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Level).IsRequired();
            this.Property(u => u.Active).IsRequired();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
