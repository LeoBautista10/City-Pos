using ITNS.ERP.Model.Credit.apis.MoonFlow;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.MoonFlow
{
    public class Cre_MoonFlowTransaccionesConfiguration : EntityTypeConfiguration<Cre_MoonFlowTransacciones>
    {
        public Cre_MoonFlowTransaccionesConfiguration()
        {
            this.ToTable("Tb_Cre_MoonFlowTransacciones");

            this.HasKey(m => m.Id);


            this.Property(c => c.Tipo).IsRequired();
            this.Property(c => c.Fecha).IsRequired();
            this.Property(c => c.Referencia1).IsOptional().HasMaxLength(100);
            this.Property(c => c.Referencia2).IsOptional().HasMaxLength(100);
            this.Property(c => c.Referencia3).IsOptional().HasMaxLength(100);
            this.Property(c => c.Referencia4).IsOptional().HasMaxLength(100);


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
