using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class SAT_CPorte_MaterialPeligrosoConfigurations: EntityTypeConfiguration<SAT_CPorte_MaterialPeligroso>
    {
        public SAT_CPorte_MaterialPeligrosoConfigurations() {
            this.ToTable("Tb_Sys_SAT_CPorte_MaterialPeligroso");
            this.HasKey(m => m.Id);
            this.HasIndex(m => m.Code).IsUnique();

            this.Property(u => u.Code).IsRequired().HasMaxLength(6);
            this.Property(u => u.Description).IsRequired().HasMaxLength(600);
            this.Property(u => u.Clase_Division).IsOptional().HasMaxLength(6);
            this.Property(u => u.PeligroSecundario).IsOptional().HasMaxLength(6);
            this.Property(u => u.TechnicalName).IsOptional().HasMaxLength(600);
            this.Property(m => m.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }

    }
}
