using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class PickingList_TransferInformationConfigurations : EntityTypeConfiguration<PickingList_TransferInformation>
    {
        public PickingList_TransferInformationConfigurations()
        {
            this.ToTable("Tb_PiL_PickingListTransferInformation");
            this.HasKey(m => m.PickingListId_FK);

            this.HasOptional(a => a.AutoTransporte)
                .WithMany(a => a.PickingList_TransferInformation)
                .HasForeignKey(a => a.AutoTransporteId_FK);

            this.HasOptional(a => a.IdentificacionVehicular)
                .WithMany(a => a.PickingList_TransferInformation)
                .HasForeignKey(a => a.IdentificacionVehicularId_FK);

            this.HasOptional(a => a.Seguros)
                .WithMany(a => a.PickingList_TransferInformation)
                .HasForeignKey(a => a.SeguroId_FK);

            this.HasOptional(a => a.Remolques)
                .WithMany(a => a.PickingList_TransferInformation)
                .HasForeignKey(a => a.RemolqueId_FK);

            this.HasOptional(a => a.TiposFigura)
                .WithMany(a => a.PickingList_TransferInformation)
                .HasForeignKey(a => a.TiposFiguraTransporteId_FK);

        

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }

    }
}
