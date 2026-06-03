using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class Cre_KnoxGuardLogConfiguration : EntityTypeConfiguration<Cre_KnoxGuardLog>
    {
        public Cre_KnoxGuardLogConfiguration()
        {
            this.ToTable("Tb_Cre_KnoxGuardLog");

            this.HasKey(m => m.Id);
            this.Property(c => c.Info).IsRequired();
            this.Property(c => c.Fecha).IsRequired();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
