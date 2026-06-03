using ITNS.ERP.Model.Credit.apis.Conekta;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.Conekta
{
    public class Cre_ConektaClienteConfiguration : EntityTypeConfiguration<Cre_ConektaCliente>
    {
        public Cre_ConektaClienteConfiguration()
        {

            this.ToTable("Tb_Cre_ConektaCliente");

            this.HasKey(m => m.Id);

            this.HasRequired(c => c.CreCliente)
                .WithOptional(cl => cl.ConektaCliente);


            this.Property(c => c.CustomerId).IsRequired();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
