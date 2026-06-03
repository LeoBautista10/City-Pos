using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_DinamicoBeneficiosConfiguration : EntityTypeConfiguration<Cre_DinamicoBeneficios>
    {
        public Cre_DinamicoBeneficiosConfiguration()
        {

            this.ToTable("Tb_Cre_DinamicoBeneficios");

            this.HasKey(m => m.Id);

            this.HasRequired(x => x.Cre_Dinamico)
            .WithMany(x => x.CreDinamicoBeneficios)
            .HasForeignKey(x => x.Cre_Dinamico_FK);


            this.Property(c => c.Valor).IsRequired();
            this.Property(c => c.Enganche).IsRequired();
            this.Property(c => c.Intereses).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }

    }
}
