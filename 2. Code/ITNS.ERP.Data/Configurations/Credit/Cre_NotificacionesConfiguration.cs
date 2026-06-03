using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_NotificacionesConfiguration : EntityTypeConfiguration<Cre_Notificaciones>
    {

        public Cre_NotificacionesConfiguration() 
        {
            this.ToTable("Tb_Cre_Notificaciones");
            this.HasKey(m => m.Id);


            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK,
                m.DiasVencidos
            }).IsUnique();

            this.HasRequired(s => s.Company)
            .WithMany(c => c.Cre_Notificaciones)
            .HasForeignKey(s => s.Cat_CompanyId_FK);



            this.Property(c => c.Active).IsRequired();
            this.Property(c => c.DiasVencidos).IsRequired();
            this.Property(c => c.Email).IsRequired();
            this.Property(c => c.Push).IsRequired();
            this.Property(c => c.SMS).IsRequired();
            this.Property(c => c.WhatsApp).IsRequired();

            this.Property(c => c.TemplateEmail).IsOptional();
            this.Property(c => c.TemplatePush).IsOptional();
            this.Property(c => c.TemplateSMS).IsOptional();
            this.Property(c => c.TemplateWhatsApp).IsOptional();



            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }




    }
}
