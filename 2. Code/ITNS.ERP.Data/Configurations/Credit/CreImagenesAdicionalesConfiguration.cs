using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class CreImagenesAdicionalesConfiguration : EntityTypeConfiguration<CreImagenesAdicionales>
    {
        public CreImagenesAdicionalesConfiguration()
        {
            this.ToTable("Tb_Cre_ImagenesAdicionales");
            this.HasKey(a => a.Id);

            //this.HasRequired(a => a.User)
            //  .WithMany(a => a.CreImagenesAdicionales)
            //  .HasForeignKey(a => a.Created_User);



            this.Property(m => m.Referencia).IsOptional().HasMaxLength(100);
            this.Property(c => c.ReferenciaUsada).IsRequired();
            this.Property(m => m.ImagenTag).IsOptional();
            this.Property(m => m.ImagenReferencia).IsOptional().HasMaxLength(200);

            this.Property(m => m.HoraLimite).IsRequired();

            this.Property(c => c.Created_User).IsOptional();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();


        }

       
    }
}
