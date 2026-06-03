using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity.ModelConfiguration;
using ITNS.ERP.Model;

namespace ITNS.ERP.Data.Configurations
{
   public class KPIS_ParametersItemsConfigurations : EntityTypeConfiguration<KPIS_ParametersItems>
    {
        public KPIS_ParametersItemsConfigurations()
        {
            this.ToTable("Tb_KPIS_ParametersItems");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.KPIS_Parameters)
                .WithMany(a => a.KPIS_ParametersItems)
                .HasForeignKey(a => a.KPIS_ParametersId_FK);


            this.Property(a => a.Month).IsRequired();
            this.Property(a => a.Value).IsOptional();
            this.Property(a => a.ParameterOrValue).IsRequired();
            this.Property(a => a.Color).IsOptional();
            this.Property(a => a.PercentageComplete).IsOptional();
            this.Property(a => a.Closed).IsRequired();
            this.Property(a => a.FinalBalance_CXC).IsOptional();
            this.Property(a => a.FinalBalance_CXP).IsOptional();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
            
        }
    }
}
