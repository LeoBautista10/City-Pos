using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class CreAppLogConfiguration : EntityTypeConfiguration<CreAppLog>
    {
        public CreAppLogConfiguration()
        {

            this.ToTable("Tb_Cre_AppLog");

            this.HasKey(m => m.Id);

            this.Property(c => c.Tipo).IsRequired();
            this.Property(c => c.Telefono).IsOptional().HasMaxLength(15);
            this.Property(c => c.CreditoId_FK).IsOptional();
            this.Property(c => c.Fecha).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();


        }
    }
}
