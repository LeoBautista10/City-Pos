using ITNS.ERP.Model.HeyBank.VAAS;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.HeyBank.VAAS
{
    public class HeyBankVAASConfigConfiguration : EntityTypeConfiguration<HeyBankVAASConfig>
    {
        public HeyBankVAASConfigConfiguration()
        {

            this.ToTable("Tb_HeyBank_VAAS_Config");

            this.HasKey(m => m.Id);


            this.Property(c => c.Nombre).IsRequired().HasMaxLength(50);
            this.Property(c => c.Valor).IsRequired();
            this.Property(c => c.Encrypt).IsRequired();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }

    }
}
