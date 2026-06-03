using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    class CreAppMsgToSendConfiguration : EntityTypeConfiguration<CreAppMsgToSend>
    {
        public CreAppMsgToSendConfiguration()
        {

            this.ToTable("Tb_Cre_AppMsgToSend");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Credito)
            .WithMany(c => c.AppMsgToSend)
            .HasForeignKey(s => s.CreditoId_FK);

            this.Property(c => c.NombreCliente).IsRequired().HasMaxLength(250);
            this.Property(c => c.Telefono).IsRequired().HasMaxLength(10);
            this.Property(c => c.MensajeHeader).IsRequired().HasMaxLength(100);
            this.Property(c => c.MensajeDetalle).IsRequired();
            this.Property(c => c.ImgPath).IsRequired().HasMaxLength(300);
            this.Property(c => c.Estatus).IsRequired();
            this.Property(c => c.FechaEntrega).IsOptional();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();


        }

    }
}
