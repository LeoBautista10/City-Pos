using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    public class CreAppMsgPopupConfiguration : EntityTypeConfiguration<CreAppMsgPopup>
    {
        public CreAppMsgPopupConfiguration()
        {

            this.ToTable("Tb_Cre_AppMsgPopup");

            this.HasKey(m => m.Id);

            this.HasOptional(s => s.Credito)
            .WithMany(c => c.AppMsgPopup)
            .HasForeignKey(s => s.CreditoId_FK);


            this.Property(c => c.MensajeHeader).IsRequired().HasMaxLength(100);
            this.Property(c => c.MensajeDetalle).IsRequired();
            this.Property(c => c.ImgPath).IsRequired().HasMaxLength(300);
            this.Property(c => c.Telefono).IsOptional().HasMaxLength(10);
            this.Property(c => c.Filtro).IsOptional();

            this.Property(c => c.Activo).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();


        }

    }
}
