using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Catalog
{
   public class ConfigPACSConfigurations : EntityTypeConfiguration<ConfigPACS>
    {
        public ConfigPACSConfigurations() {
            this.ToTable("Tb_Cat_ConfigPacs");
            this.HasKey(m => m.Id);

            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,
                m.PACId
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.ConfigPACS)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.Property(c => c.PACId).IsRequired();

            this.Property(c => c.UserName).IsRequired().HasMaxLength(250);
            this.Property(c => c.Password).IsRequired().HasMaxLength(250);
            this.Property(c => c.Active).IsRequired();
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }


    }
}
