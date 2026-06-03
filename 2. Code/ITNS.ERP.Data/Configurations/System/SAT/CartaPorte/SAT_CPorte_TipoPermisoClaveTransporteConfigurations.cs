using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class SAT_CPorte_TipoPermisoClaveTransporteConfigurations : EntityTypeConfiguration<SAT_CPorte_TipoPermisoClaveTransporte>
    {
        public SAT_CPorte_TipoPermisoClaveTransporteConfigurations()
        {
            this.ToTable("Tb_Sys_SAT_CPorte_TipoPermisoClaveTransporte");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.SAT_CPorte_TipoPermiso)
                .WithMany(a => a.SAT_CPorte_TipoPermisoClaveTransporte)
                .HasForeignKey(a => a.Sys_SAT_CPorte_TipoPermisoId_FK);

            this.HasRequired(a => a.SAT_CPorte_CveTransporte)
                .WithMany(a => a.SAT_CPorte_TipoPermisoClaveTransporte)
                .HasForeignKey(a => a.Sys_SAT_CPorte_CveTransporte_Id_FK);


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
