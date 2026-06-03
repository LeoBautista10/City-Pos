using ITNS.ERP.Model.HeyBank.VAAS;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.HeyBank.VAAS
{
    public class HeyBankVAASLogConfiguration : EntityTypeConfiguration<HeyBankVAASLog>
    {
        public HeyBankVAASLogConfiguration()
        {

            this.ToTable("Tb_HeyBank_VAAS_Log");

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
