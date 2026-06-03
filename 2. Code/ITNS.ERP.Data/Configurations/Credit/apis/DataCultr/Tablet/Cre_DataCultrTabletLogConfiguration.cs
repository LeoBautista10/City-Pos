using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Cre_DataCultrTabletLogConfiguration : EntityTypeConfiguration<Cre_DataCultrTabletLog>
    {
        public Cre_DataCultrTabletLogConfiguration()
        {
            this.ToTable("Tb_Cre_DataCultrTabletLog");

            this.HasKey(m => m.Id);
            this.Property(c => c.Info).IsRequired().HasMaxLength(5000);
            this.Property(c => c.Fecha).IsRequired();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
