using ITNS.ERP.Model.HeyBank.TAAS;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.HeyBank.TAAS
{
    public class HeyBankTAASLogConfiguration : EntityTypeConfiguration<HeyBankTAASLog>
    {
        public HeyBankTAASLogConfiguration()
        {

            this.ToTable("Tb_HeyBank_TAAS_Log");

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
