using ITNS.ERP.Model.Catalog.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Catalog.Credit
{
    class Cre_WorkFlow_MeasurementConfiguration : EntityTypeConfiguration<Cre_WorkFlow_Measurement>
    {
        public Cre_WorkFlow_MeasurementConfiguration()
        {
            this.ToTable("Tb_Cre_WorkFlow_Measurement");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Cre_WorkFlowType)
            .WithMany(a => a.Cre_WorkFlowMeasurement)
            .HasForeignKey(a => a.Cre_CreWorkFlowTypeId_FK);


            this.Property(u => u.FechaInicio).IsRequired();
            this.Property(u => u.FechaFin).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }

    }
}
