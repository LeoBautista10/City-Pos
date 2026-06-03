using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class KPIS_AreasConfigurations: EntityTypeConfiguration<KPIS_Areas>
    {
        public KPIS_AreasConfigurations()
        {
            this.ToTable("Tb_Sys_KPIS_Areas");
            this.HasKey(m => m.Id);
                    
            this.Property(a => a.Name).IsRequired().HasMaxLength(25);
            this.Property(a => a.Description).IsOptional().HasMaxLength(500);
            this.Property(a => a.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
