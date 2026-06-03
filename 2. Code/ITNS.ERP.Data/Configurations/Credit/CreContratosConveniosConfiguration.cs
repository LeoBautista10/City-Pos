using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    class CreContratosConveniosConfiguration : EntityTypeConfiguration<CreContratosConvenios>
    {
        public CreContratosConveniosConfiguration()
        {
            this.ToTable("Tb_Cre_ContratosConvenios");

            this.HasKey(m => m.Id);

            this.HasRequired(x => x.Cre_Convenio)
            .WithMany(x => x.CreContratosConvenio)
            .HasForeignKey(x => x.Cre_ConvenioId_FK);

            this.Property(c => c.NombreContrato).IsRequired().HasMaxLength(100);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
