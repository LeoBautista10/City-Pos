using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    class CreConvenioComisionConciliacionLogConfiguration : EntityTypeConfiguration<CreConvenioComisionConciliacionLog>
    {
        public CreConvenioComisionConciliacionLogConfiguration()
        {

            this.ToTable("Tb_Cre_ConvenioComisionConciliacionLog");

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
