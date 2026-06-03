using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class Vales_FileConfigurations : EntityTypeConfiguration<Vales_File>
    {
        public Vales_FileConfigurations()
        {
            this.ToTable("Tb_Val_ValesFile");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Vales)
               .WithMany(a => a.Vales_File)
               .HasForeignKey(a => a.Tb_Val_ValesId_Fk);

            this.Property(u => u.Name).IsRequired();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
