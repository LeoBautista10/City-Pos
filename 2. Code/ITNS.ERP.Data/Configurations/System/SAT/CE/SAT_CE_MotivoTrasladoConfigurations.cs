using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class SAT_CE_MotivoTrasladoConfigurations: EntityTypeConfiguration<SAT_CE_MotivoTraslado>
    {
        public SAT_CE_MotivoTrasladoConfigurations()
        {
            this.ToTable("Tb_Sys_SAT_CE_MotivoTraslado");
            this.HasKey(m => m.Id);
            this.HasIndex(m => m.Code).IsUnique();

            this.Property(u => u.Code).IsRequired().HasMaxLength(3);
            this.Property(u => u.Description).IsRequired().HasMaxLength(120);
            this.Property(m => m.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
