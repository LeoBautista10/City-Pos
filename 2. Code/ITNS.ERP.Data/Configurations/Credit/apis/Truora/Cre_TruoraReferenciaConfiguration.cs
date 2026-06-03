using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class Cre_TruoraReferenciaConfiguration : EntityTypeConfiguration<Cre_TruoraReferencia>
    {
        public Cre_TruoraReferenciaConfiguration()
        {
            this.ToTable("Tb_Cre_TruoraReferencia");
            this.HasKey(m => m.Id);

            this.Property(c => c.ProcessId).IsRequired().HasMaxLength(150);
            this.Property(c => c.ProcessStatus).IsOptional().HasMaxLength(150);
            this.Property(c => c.ProcessDetail).IsOptional();
            this.Property(c => c.CreClienteId_Ref).IsOptional();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
