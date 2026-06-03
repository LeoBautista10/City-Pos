using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class Cre_TrustonicConfigConfiguration : EntityTypeConfiguration<Cre_TrustonicConfig>
    {
        public Cre_TrustonicConfigConfiguration()
        {
            this.ToTable("Tb_Cre_TrustonicConfig");
            this.HasKey(m => m.Id);

            this.Property(c => c.Nombre).IsRequired().HasMaxLength(250);
            this.Property(c => c.Valor).IsRequired().HasMaxLength(300);


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }

    }
}
