using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    public class Cre_DinamicoPonderacionClienteConfiguration : EntityTypeConfiguration<Cre_DinamicoPonderacionCliente>
    {
        public Cre_DinamicoPonderacionClienteConfiguration()
        {

            this.ToTable("Tb_Cre_DinamicoPonderacionCliente");

            this.HasKey(m => m.Id);

            this.Property(c => c.Tipo).IsRequired();
            this.Property(c => c.Ponderacion).IsRequired().HasPrecision(18, 2);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }

    }
}
